<template>
  <section class="company-info-section">
    <div class="container">
      <div class="company-card" v-if="profile">
        <div class="company-header">
          <div class="company-main-info">
            <img :src="profile.logoUrl || defaultLogo" alt="Company Logo" class="company-logo">
            <div class="company-text-info">
              <h1 class="company-name">{{ profile.companyName }}</h1>
              <p class="company-tagline">{{ profile.description }}</p>
            </div>
          </div>
        </div>

        <div class="company-details">
          <div class="details-grid">
            <div class="info-item">
              <div class="info-icon"><i class="bi bi-calendar-event"></i></div>
              <div class="info-content">
                <h5>سال تأسیس</h5>
                <p>{{ profile.establishedYear || "نامشخص" }}</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon"><i class="bi bi-geo-alt"></i></div>
              <div class="info-content">
                <h5>موقعیت</h5>
                <p>{{ profile.location || "نامشخص" }}</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon"><i class="bi bi-briefcase"></i></div>
              <div class="info-content">
                <h5>حوزه فعالیت</h5>
                <p>{{ profile.businessArea || "نامشخص" }}</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon"><i class="bi bi-people"></i></div>
              <div class="info-content">
                <h5>تعداد کارکنان</h5>
                <p>{{ profile.employeeCount || "نامشخص" }}</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon"><i class="bi bi-person-badge"></i></div>
              <div class="info-content">
                <h5>مدیرعامل</h5>
                <p>{{ profile.ceoName || "نامشخص" }}</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon"><i class="bi bi-cpu"></i></div>
              <div class="info-content">
                <h5>فناوری‌های مورد استفاده</h5>
                <p>{{ profile.usedTechnologies || "نامشخص" }}</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon"><i class="bi bi-envelope"></i></div>
              <div class="info-content">
                <h5>ایمیل</h5>
                <p>{{ profile.email || "نامشخص" }}</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon"><i class="bi bi-globe"></i></div>
              <div class="info-content">
                <h5>وبسایت</h5>
                <p>{{ profile.website || "نامشخص" }}</p>
              </div>
            </div>
          </div>

          <button class="btn-edit-company" @click="goToEditPage">
            <i class="bi bi-pencil-square me-2"></i>
            ویرایش اطلاعات شرکت
          </button>
        </div>
      </div>

      <p v-else>در حال بارگذاری اطلاعات شرکت...</p>
    </div>
  </section>

  <!-- Job List -->
  <section class="job-listings">
    <div class="container">
      <div class="section-header">
        <h2 class="section-title">آگهی‌های شغلی شرکت</h2>

        <button class="btn-add-job" @click="goToCreateJobPost">
          <i class="bi bi-plus-circle me-2"></i>
          افزودن آگهی جدید
        </button>
      </div>

      <p v-if="loadingJobs">در حال بارگذاری آگهی‌ها...</p>

      <div class="row" v-else>
        <div class="col-lg-6" v-for="job in jobs" :key="job.id">
          <JobPostCard :job="job" :onDeleted="removeJobFromList" />
        </div>

        <p v-if="jobs.length === 0">هنوز هیچ آگهی ثبت نکرده‌اید.</p>
      </div>
    </div>
  </section>
</template>

<script>
  import { ref, onMounted, defineAsyncComponent } from "vue";
  import { useRouter } from "vue-router";
  import api from "../api/axios";

  const JobPostCard = defineAsyncComponent(() =>
    import("../Pages/JobPostCard.vue")
  );

  export default {
    components: { JobPostCard },
    setup() {
      const router = useRouter();
      const profile = ref(null);
      const jobs = ref([]);
      const loadingJobs = ref(true);

      const defaultLogo = "https://cdn.pixabay.com/photo/2017/01/08/21/11/logo-1964128_1280.png";

      const fetchProfile = async () => {
        try {
          const response = await api.get("/company/profile", { withCredentials: true });
          profile.value = response.data;
        } catch (error) {
          console.error("خطا در دریافت اطلاعات شرکت:", error);
        }
      };

      const fetchJobs = async () => {
        try {
          const res = await api.get("/company/jobposts", { withCredentials: true });
          jobs.value = res.data;
        } catch (error) {
          console.error("خطا در دریافت آگهی‌ها:", error);
        } finally {
          loadingJobs.value = false;
        }
      };

      const goToEditPage = () => router.push("/editcompanyinfopage");
      const goToCreateJobPost = () => router.push("/CreateJobPost");

      const removeJobFromList = (deletedJobId) => {
        jobs.value = jobs.value.filter(job => job.id !== deletedJobId);
      };

      onMounted(() => {
        fetchProfile();
        fetchJobs();
      });

      return { profile, defaultLogo, goToEditPage, goToCreateJobPost, jobs, loadingJobs, removeJobFromList };
    }
  };
</script>
