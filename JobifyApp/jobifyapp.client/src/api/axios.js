// src/api/axios.js
import axios from "axios";

const api = axios.create({
  baseURL: "https://localhost:7261/api", // آدرس بک‌اند ASP.NET Core
  headers: {
    "Content-Type": "application/json"
  },
  withCredentials: true // ⚡ مهم برای ارسال کوکی‌ها
});

// متد کمکی برای بررسی ورود کاربر
export const checkAuth = async () => {
  try {
    const response = await api.get("/auth/checktoken"); // endpoint ای که 200 یا 401 برمی‌گرداند
    return response.status === 200;
  } catch {
    return false;
  }
};

export default api;
