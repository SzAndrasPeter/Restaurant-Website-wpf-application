const express = require('express');
const fs = require('fs');
const path = require('path');
const cors = require('cors');

const app = express();
const PORT = 3000;
const DATA_FILE = path.join(__dirname + "/../application/RestaurantWPF/RestaurantWPF/bin/Debug/net8.0-windows/reservation.json");

app.use(express.json());
app.use(cors());
app.use(express.static(__dirname)); 

app.get('/', (req, res) => {
    res.sendFile(path.join(__dirname, 'index.html'));
});

app.post('/api/foglalas', (req, res) => {
    const newReservation = req.body;

    fs.readFile(DATA_FILE, 'utf8', (err, data) => {
        let reservations = [];
        if (!err && data) {
            try {
                reservations = JSON.parse(data);
            } catch (parseError) {
                return res.status(500).json({ error: 'Hibás JSON formátum a fájlban.' });
            }
        }
        
        reservations.push(newReservation);

        fs.writeFile(DATA_FILE, JSON.stringify(reservations, null, 2), (writeErr) => {
            if (writeErr) {
                return res.status(500).json({ error: 'Nem sikerült elmenteni a foglalást.' });
            }
            res.status(201).json({ message: 'Foglalás sikeresen mentve!', data: newReservation });
        });
    });
});



app.listen(PORT, () => {
    console.log(`Szerver fut a ${PORT} porton`);
});