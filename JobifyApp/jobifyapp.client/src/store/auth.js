import { ref } from "vue";

// ذخیره وضعیت ورود در localStorage
const storedAuthStatus = localStorage.getItem("isLoggedIn");

export const isLoggedIn = ref(storedAuthStatus === "true");
