// init.js - crea una colección users con un usuario de prueba (contraseña en claro intencional)
db = db.getSiblingDB('retodb');
db.users.insertOne({ Username: 'demo', Password: 'demo123', Roles: ['admin'] });
