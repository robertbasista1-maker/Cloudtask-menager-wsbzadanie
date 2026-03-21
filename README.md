# ☁️ Cloud App Project

Projekt demonstracyjny architektury mikroserwisowej skonteneryzowanej za pomocą Docker.

## 🚀 Architektura
Aplikacja składa się z trzech usług:
1. **Frontend**: React + Vite serwowany przez Nginx (Port 8082)
2. **Backend**: Node.js Express API (Port 8081)
3. **Database**: PostgreSQL (Port 5432)

## 🛠️ Uruchomienie lokalne
Aby uruchomić projekt, należy posiadać zainstalowanego Dockera i wykonać komendę:
```bash
docker compose up -d --build