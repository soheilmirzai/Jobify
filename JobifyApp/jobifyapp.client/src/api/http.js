import axios from "axios";

// central Axios instance
const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || "https://localhost:5001/api",
  headers: {
    "Content-Type": "application/json"
  }
});

export default api;
