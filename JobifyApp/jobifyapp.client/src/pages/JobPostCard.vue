<template>
  <div class="job-card">
    <div class="job-header">
      <div class="job-category-side">
        <span class="job-category">{{ job.categoryName }}</span>
      </div>

      <div class="job-info">
        <h3 class="job-title">{{ job.title }}</h3>

        <!-- ⭐ کلاس پویا بر اساس داده -->
        <span :class="statusClass">
          <i :class="statusIcon"></i> {{ translatedStatus }}
        </span>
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
          <span>{{ employmentTypeFa }}</span>
        </div>

      </div>

      <div class="job-actions">
        <button class="btn btn-edit btn-sm">
          <i class="bi bi-pencil-square"></i> ویرایش
        </button>

        <button class="btn btn-delete btn-sm">
          <i class="bi bi-trash"></i> حذف
        </button>
      </div>
    </div>
  </div>
</template>

<script>
  export default {
    props: ["job"],

    computed: {
      // ⭐ ترجمه‌ی نوع استخدام
      employmentTypeFa() {
        const map = {
          FullTime: "تمام وقت",
          PartTime: "پاره وقت",
          Remote: "دورکاری"
        };
        return map[this.job.employmentType] || "نامشخص";
      },

      // ⭐ ترجمه وضعیت
      translatedStatus() {
        const map = {
          Approved: "تایید شده",
          UnderReview: "در حال بررسی",
          Rejected: "رد شده"
        };
        return map[this.job.status] || "نامشخص";
      },

      // ⭐ آیکون داینامیک
      statusIcon() {
        const map = {
          Approved: "bi bi-check-circle",
          UnderReview: "bi bi-clock",
          Rejected: "bi bi-x-circle"
        };
        return map[this.job.status];
      },

      // ⭐ کلاس پویا مطابق HTML اولیه
      statusClass() {
        const map = {
          Approved: "job-status status-approved",
          UnderReview: "job-status status-pending",
          Rejected: "job-status status-rejected"
        };

        return map[this.job.status] || "job-status";
      }
    }
  };
</script>
