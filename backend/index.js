const express = require('express');
const cors = require('cors');
const app = express();

app.use(cors());

app.get('/items', (req, res) => {
  res.json([
    { id: 1, name: "Sukces! Dane z kontenera Backend" },
    { id: 2, name: "Komunikacja Axios działa" }
  ]);
});

app.listen(8081, () => console.log('Backend śmiga na 8081'));