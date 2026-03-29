import axios from "axios";

const api = axios.create({
  // Wpisujemy adres backendu na sztywno, żeby wykluczyć błąd konfiguracji
  baseURL: "http://localhost:8081/api",
});

export default api;