const express = require('express');
const http = require('http');
const path = require('path');
const { Server } = require('socket.io');

const app = express();
const server = http.createServer(app);
const io = new Server(server, {
  cors: { origin: true, methods: ['GET', 'POST'] },
  transports: ['websocket', 'polling'],
  pingInterval: 25000,
  pingTimeout: 20000
});

const PORT = process.env.PORT || 3000;
const rooms = new Map();
const waitingPlayers = [];
const playerRoom = new Map();
const playerData = new Map();
const lastShotAt = new Map();
const MAX_HP = 100;

app.use(express.static(path.join(__dirname, 'public')));
app.get('/health', (_req, res) => res.json({ ok: true, rooms: rooms.size, waiting: waitingPlayers.length }));
app.get('*', (_req, res) => res.sendFile(path.join(__dirname, 'public', 'index.html')));

function cleanName(value) {
  return String(value || 'Оператор').replace(/[<>\u0000-\u001f]/g, '').trim().slice(0, 18) || 'Оператор';
}
function makeCode() {
  const alphabet = 'ABCDEFGHJKLMNPQRSTUVWXYZ23456789';
  let code;
  do { code = Array.from({ length: 5 }, () => alphabet[Math.floor(Math.random() * alphabet.length)]).join(''); }
  while (rooms.has(code));
  return code;
}
function removeFromQueue(id) {
  for (let i = waitingPlayers.length - 1; i >= 0; i--) if (waitingPlayers[i] === id) waitingPlayers.splice(i, 1);
}
function emitMatch(room) {
  if (room.players.length !== 2) return;
  const [a, b] = room.players;
  const score = room.score || { blue: 0, red: 0 };
  io.to(a).emit('matchFound', { code: room.code, opponentName: room.names[b], team: 'blue', score });
  io.to(b).emit('matchFound', { code: room.code, opponentName: room.names[a], team: 'red', score });
  io.to(a).emit('opponentState', room.states[b]);
  io.to(b).emit('opponentState', room.states[a]);
}
function createRoomFor(socket, name) {
  leaveRoom(socket, false);
  removeFromQueue(socket.id);
  const code = makeCode();
  const room = { code, score: { blue: 0, red: 0 }, players: [socket.id], names: { [socket.id]: name }, states: { [socket.id]: { x: 0, y: 1.6, z: 15, yaw: 0, pitch: 0, hp: MAX_HP, name } }, hp: { [socket.id]: MAX_HP } };
  rooms.set(code, room);
  playerRoom.set(socket.id, code);
  socket.join(code);
  socket.emit('roomCreated', { code });
}
function joinRoom(socket, code, name) {
  const room = rooms.get(String(code || '').toUpperCase());
  if (!room) return socket.emit('serverMessage', { text: 'КОМНАТА НЕ НАЙДЕНА' });
  if (room.players.length >= 2) return socket.emit('serverMessage', { text: 'КОМНАТА УЖЕ ЗАПОЛНЕНА' });
  if (room.players.includes(socket.id)) return;
  leaveRoom(socket, false);
  removeFromQueue(socket.id);
  room.players.push(socket.id);
  room.names[socket.id] = name;
  room.hp[socket.id] = MAX_HP;
  room.states[socket.id] = { x: 0, y: 1.6, z: -15, yaw: Math.PI, pitch: 0, hp: MAX_HP, name };
  playerRoom.set(socket.id, room.code);
  socket.join(room.code);
  emitMatch(room);
}
function leaveRoom(socket, notify = true) {
  removeFromQueue(socket.id);
  const code = playerRoom.get(socket.id);
  if (!code) return;
  const room = rooms.get(code);
  playerRoom.delete(socket.id);
  socket.leave(code);
  if (!room) return;
  room.players = room.players.filter(id => id !== socket.id);
  delete room.names[socket.id];
  delete room.states[socket.id];
  delete room.hp[socket.id];
  if (notify) for (const id of room.players) io.to(id).emit('opponentLeft');
  if (!room.players.length) rooms.delete(code);
}
function broadcastState(socket, raw) {
  const code = playerRoom.get(socket.id);
  const room = rooms.get(code);
  if (!room || room.players.length !== 2 || !raw || typeof raw !== 'object') return;
  const n = v => Number.isFinite(Number(v)) ? Number(v) : 0;
  const state = {
    x: Math.max(-500, Math.min(500, n(raw.x))),
    y: Math.max(-20, Math.min(100, n(raw.y))),
    z: Math.max(-500, Math.min(500, n(raw.z))),
    yaw: n(raw.yaw), pitch: n(raw.pitch),
    hp: room.hp[socket.id] ?? MAX_HP,
    name: room.names[socket.id]
  };
  room.states[socket.id] = state;
  const opponent = room.players.find(id => id !== socket.id);
  if (opponent) io.to(opponent).emit('opponentState', state);
}
function handleFire(socket, shot) {
  const now = Date.now();
  if (now - (lastShotAt.get(socket.id) || 0) < 100) return;
  lastShotAt.set(socket.id, now);
  const code = playerRoom.get(socket.id);
  const room = rooms.get(code);
  if (!room || room.players.length !== 2 || !shot) return;
  const opponentId = room.players.find(id => id !== socket.id);
  const target = room.states[opponentId];
  if (!target) return;
  const num = v => Number.isFinite(Number(v)) ? Number(v) : NaN;
  const ox = num(shot.ox), oy = num(shot.oy), oz = num(shot.oz);
  let dx = num(shot.dx), dy = num(shot.dy), dz = num(shot.dz);
  if (![ox, oy, oz, dx, dy, dz].every(Number.isFinite)) return;
  const len = Math.hypot(dx, dy, dz);
  if (len < 0.5 || len > 1.5) return;
  dx /= len; dy /= len; dz /= len;
  const tx = target.x, ty = target.y - 0.02, tz = target.z;
  const vx = tx - ox, vy = ty - oy, vz = tz - oz;
  const along = vx * dx + vy * dy + vz * dz;
  if (along <= 0 || along > 85) return;
  const miss = Math.hypot(vx - along * dx, vy - along * dy, vz - along * dz);
  if (miss > 0.85) return;
  const damage = String(shot.weapon) === 'deagle' ? 45 : 25;
  const previousHp = room.hp[opponentId] ?? MAX_HP;
  room.hp[opponentId] = Math.max(0, previousHp - damage);
  io.to(opponentId).emit('youWereHit', { hp: room.hp[opponentId] });

  if (previousHp > 0 && room.hp[opponentId] === 0) {
    room.score ||= { blue: 0, red: 0 };
    const scoringTeam = room.players[0] === socket.id ? 'blue' : 'red';
    room.score[scoringTeam]++;
    io.to(room.code).emit('scoreUpdate', room.score);
  }
  const updated = { ...target, hp: room.hp[opponentId] };
  room.states[opponentId] = updated;
  io.to(socket.id).emit('opponentState', updated);
}

io.on('connection', socket => {
  socket.on('createRoom', data => createRoomFor(socket, cleanName(data?.name)));
  socket.on('joinRoom', data => joinRoom(socket, String(data?.code || '').trim().toUpperCase(), cleanName(data?.name)));
  socket.on('quickMatch', data => {
    const name = cleanName(data?.name);
    leaveRoom(socket, false);
    const index = waitingPlayers.findIndex(id => id !== socket.id && io.sockets.sockets.has(id));
    if (index >= 0) {
      const otherId = waitingPlayers.splice(index, 1)[0];
      const other = io.sockets.sockets.get(otherId);
      if (other) {
        const code = makeCode();
        const otherName = playerData.get(otherId) || 'Оператор';
        const room = { code, score: { blue: 0, red: 0 }, players: [otherId, socket.id], names: { [otherId]: otherName, [socket.id]: name }, states: {}, hp: { [otherId]: MAX_HP, [socket.id]: MAX_HP } };
        room.states[otherId] = { x: 0, y: 1.6, z: 15, yaw: 0, pitch: 0, hp: MAX_HP, name: otherName };
        room.states[socket.id] = { x: 0, y: 1.6, z: -15, yaw: Math.PI, pitch: 0, hp: MAX_HP, name };
        rooms.set(code, room);
        for (const id of room.players) { playerRoom.set(id, code); io.sockets.sockets.get(id)?.join(code); }
        emitMatch(room);
        return;
      }
    }
    playerData.set(socket.id, name);
    waitingPlayers.push(socket.id);
    socket.emit('waiting');
  });
  socket.on('playerState', state => broadcastState(socket, state));
  socket.on('fire', shot => handleFire(socket, shot));
  socket.on('respawn', () => {
    const code = playerRoom.get(socket.id);
    const room = rooms.get(code);
    if (!room || !room.players.includes(socket.id)) return;
    room.hp[socket.id] = MAX_HP;
    const old = room.states[socket.id] || {};
    room.states[socket.id] = { ...old, x: 0, y: 1.6, z: room.players[0] === socket.id ? 15 : -15, hp: MAX_HP };
    const opponent = room.players.find(id => id !== socket.id);
    if (opponent) io.to(opponent).emit('opponentRespawn');
  });
  socket.on('leaveRoom', () => leaveRoom(socket, true));
  socket.on('disconnect', () => {
    leaveRoom(socket, true);
    removeFromQueue(socket.id);
    playerData.delete(socket.id);
    lastShotAt.delete(socket.id);
  });
});

server.listen(PORT, '0.0.0.0', () => console.log(`1v1 server listening on ${PORT}`));
