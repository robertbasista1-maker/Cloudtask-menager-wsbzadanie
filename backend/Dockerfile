FROM node:20-alpine
WORKDIR /app

# Kopiujemy pliki zależności
COPY package*.json ./
RUN npm install

# Kopiujemy resztę kodu
COPY . .

# Wystawiamy port, na którym działa Twój Express (zgodnie z .env to 8081)
EXPOSE 8081

# Komenda startowa
CMD ["node", "index.js"]