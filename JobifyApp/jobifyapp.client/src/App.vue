<script>
  import Header from "./components/Header.vue";
  import Footer from "./components/Footer.vue";
  import { isLoggedIn } from "./store/auth";

  // هنگام بارگذاری صفحه، وضعیت ورود از localStorage خوانده می‌شود
  if (localStorage.getItem("isLoggedIn") === "true") {
    isLoggedIn.value = true;
  } else {
    isLoggedIn.value = false;
  }

  export default {
    components: { Header, Footer }
  };
</script>

<template>

  <Header />

  <router-view />

  <!-- Footer -->
  <Footer />



</template>
