<template>
  <!-- Hero Section -->
  <section class="hero-section">
    <div class="container">
      <div class="row justify-content-center text-center">
        <div class="col-lg-8 animate-fade-in">
          <h1 class="hero-title">شغل رویایی خود را پیدا کنید</h1>
          <p class="hero-subtitle">هزاران موقعیت شغلی در شرکت‌های معتبر در انتظار شماست</p>
          <div class="d-flex gap-2 flex-wrap justify-content-center">
            <span class="badge bg-primary p-2">توسعه نرم‌افزار</span>
            <span class="badge bg-success p-2">طراحی UI/UX</span>
            <span class="badge bg-info p-2">بازاریابی</span>
            <span class="badge bg-warning p-2">مدیریت</span>
          </div>
        </div>
      </div>
    </div>
  </section>

  <!-- Filter Section -->
  <section class="container">
    <div class="filter-section animate-fade-in delay-2">
      <h3 class="filter-title">فیلتر آگهی‌ها</h3>
      <form @submit.prevent="applyFilter">
        <div class="row g-3">
          <div class="col-md-4">
            <label for="jobTitle" class="form-label">عنوان شغلی</label>
            <input type="text" class="form-control" id="jobTitle" v-model="filter.title" placeholder="مثلا: توسعه دهنده فرانت‌اند">
          </div>
          <div class="col-md-3">
            <label for="jobCategory" class="form-label">دسته شغلی</label>
            <select class="form-select" id="jobCategory" v-model="filter.categoryId">
              <option :value="null">همه دسته‌ها</option>
              <option v-for="cat in categories" :key="cat.id" :value="cat.id">{{ cat.name }}</option>
            </select>
          </div>
          <div class="col-md-3">
            <label for="companyName" class="form-label">نام شرکت</label>
            <input type="text" class="form-control" id="companyName" v-model="filter.companyName" placeholder="مثلا: شرکت فناوران">
          </div>
          <div class="col-md-2">
            <label for="jobStatus" class="form-label">وضعیت آگهی</label>
            <select class="form-select" id="jobStatus" v-model="filter.status">
              <option value="">همه وضعیت‌ها</option>
              <option value="Approved">تایید شده</option>
              <option value="UnderReview">در حال بررسی</option>
              <option value="Rejected">رد شده</option>
            </select>
          </div>
          <div class="col-12 mt-4">
            <button type="submit" class="btn btn-primary">
              <i class="bi bi-search me-2"></i>
              جستجو
            </button>
            <button type="button" class="btn btn-outline-secondary me-2" @click="resetFilter">
              <i class="bi bi-arrow-clockwise me-2"></i>
              بازنشانی
            </button>
          </div>
        </div>
      </form>
    </div>
  </section>

  <!-- Job Listings -->
  <section class="job-listings">
    <div class="container">
      <h2 class="section-title animate-fade-in">آگهی‌های شغلی</h2>

      <div class="row">
        <div v-if="loading" class="col-12 text-center mt-3">در حال بارگذاری آگهی‌ها...</div>

        <div v-else-if="jobs.items.length === 0" class="col-12 text-center mt-3">هیچ آگهی‌ای پیدا نشد.</div>

        <div class="col-lg-6 animate-fade-in delay-1" v-for="job in jobs.items" :key="job.id">
          <div class="job-card">
            <div class="job-header">
              <div class="job-category-side">
                <span class="job-category">{{ job.categoryName }}</span>
                <span :class="statusClass(job.status)">{{ translatedStatus(job.status) }}</span>
              </div>
              <img :src="job.companyLogoUrl || defaultLogo" alt="Company Logo" class="company-logo">
              <div class="job-info">
                <h3 class="job-title">{{ job.title }}</h3>
                <p class="company-name-small">{{ job.companyName }}</p>
              </div>
            </div>
            <div class="job-details">
              <div class="job-meta">
                <div class="meta-item">
                  <i class="bi bi-geo-alt"></i>
                  <span>{{ job.cityName }}</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-cash"></i>
                  <span>{{ job.salaryRange }}</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-clock"></i>
                  <span>{{ employmentTypeFa(job.employmentType) }}</span>
                </div>
              </div>
              <button class="btn-apply">ارسال رزومه</button>
            </div>
          </div>
        </div>
      </div>

      <!-- Pagination -->
      <nav aria-label="Page navigation" class="mt-5 animate-fade-in delay-3">
        <ul class="pagination justify-content-center">
          <li class="page-item" :class="{ disabled: filter.pageIndex === 1 }">
            <button class="page-link" @click="changePage(filter.pageIndex - 1)">قبلی</button>
          </li>
          <li class="page-item" v-for="page in totalPages" :key="page" :class="{ active: filter.pageIndex === page }">
            <button class="page-link" @click="changePage(page)">{{ page }}</button>
          </li>
          <li class="page-item" :class="{ disabled: filter.pageIndex === totalPages }">
            <button class="page-link" @click="changePage(filter.pageIndex + 1)">بعدی</button>
          </li>
        </ul>
      </nav>
    </div>
  </section>
</template>

<script>
  import { ref, onMounted, computed } from "vue";
  import api from "../api/axios";

  export default {
    setup() {
      const jobs = ref({ items: [], totalCount: 0 });
      const categories = ref([]);
      const loading = ref(false);
      const defaultLogo = "https://cdn.pixabay.com/photo/2017/01/08/21/11/logo-1964128_1280.png";

      const filter = ref({
        title: "",
        categoryId: null,
        companyName: "",  // <--- نام شرکت اضافه شد
        status: "",       // فیلتر وضعیت حفظ شد
        pageIndex: 1,
        pageSize: 10
      });

      const totalPages = computed(() => Math.ceil(jobs.value.totalCount / filter.value.pageSize));

      const fetchCategories = async () => {
        try {
          const res = await api.get("/admin/job-categories");
          categories.value = res.data;
        } catch (err) {
          console.error("خطا در دریافت دسته‌ها:", err);
        }
      };

      const fetchJobs = async () => {
        loading.value = true;
        try {
          const res = await api.get("/admin/get-jobposts", { params: filter.value });
          jobs.value = res.data;
        } catch (err) {
          console.error("خطا در دریافت آگهی‌ها:", err);
        } finally {
          loading.value = false;
        }
      };

      const applyFilter = () => {
        filter.value.pageIndex = 1;
        fetchJobs();
      };

      const resetFilter = () => {
        filter.value = { ...filter.value, title: "", categoryId: null, companyName: "", status: "", pageIndex: 1 };
        fetchJobs();
      };

      const changePage = (page) => {
        if (page < 1 || page > totalPages.value) return;
        filter.value.pageIndex = page;
        fetchJobs();
      };

      const employmentTypeFa = (type) => {
        const map = { FullTime: "تمام وقت", PartTime: "پاره وقت", Remote: "دورکاری", Project: "پروژه‌ای" };
        return map[type] || "نامشخص";
      };

      const translatedStatus = (status) => {
        const map = { Approved: "تایید شده", UnderReview: "در حال بررسی", Rejected: "رد شده" };
        return map[status] || "نامشخص";
      };

      const statusClass = (status) => {
        const map = { Approved: "job-status status-approved", UnderReview: "job-status status-pending", Rejected: "job-status status-rejected" };
        return map[status] || "job-status";
      };

      onMounted(() => {
        fetchCategories();
        fetchJobs();
      });

      return {
        jobs,
        categories,
        loading,
        filter,
        defaultLogo,
        applyFilter,
        resetFilter,
        changePage,
        totalPages,
        employmentTypeFa,
        translatedStatus,
        statusClass
      };
    }
  };
</script>
