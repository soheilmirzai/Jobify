// src/api/axios.js
import axios from "axios";

const api = axios.create({
  baseURL: "https://localhost:7261/api", // آدرس بک‌اند ASP.NET Core تو
  headers: {
    "Content-Type": "application/json"
  }
});

export default api;
