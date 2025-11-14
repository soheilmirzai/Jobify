<template>
  <div class="job-card">
    <div class="job-header">
      <div class="job-category-side">
        <span class="job-category">{{ job.categoryName }}</span>
      </div>

      <div class="job-info">
        <h3 class="job-title">{{ job.title }}</h3>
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
        <!-- دکمه ویرایش -->
        <button class="btn btn-edit btn-sm" @click="editJobPost">
          <i class="bi bi-pencil-square"></i> ویرایش
        </button>

        <!-- دکمه حذف با SweetAlert2 -->
        <button class="btn btn-delete btn-sm" @click="confirmDelete">
          <i class="bi bi-trash"></i> حذف
        </button>
      </div>
    </div>
  </div>
</template>

<script>
  import { useRouter } from "vue-router";
  import api from "../api/axios";
  import Swal from "sweetalert2";

  export default {
    props: ["job", "onDeleted"],
    setup(props) {
      const router = useRouter();

      const editJobPost = () => {
        router.push({ name: "EditJobPost", params: { id: props.job.id } });
      };

      const confirmDelete = async () => {
        const result = await Swal.fire({
          title: 'آیا مطمئن هستید؟',
          text: "این عمل غیرقابل بازگشت است!",
          icon: 'warning',
          showCancelButton: true,
          confirmButtonColor: '#d33',
          cancelButtonColor: '#3085d6',
          confirmButtonText: 'بله، حذف کن',
          cancelButtonText: 'انصراف'
        });

        if (result.isConfirmed) {
          try {
            const response = await api.delete(`/company/delete-jobpost/${props.job.id}`);
            Swal.fire('حذف شد!', response.data.message, 'success');

            // حذف از لیست بدون رفرش
            if (props.onDeleted) props.onDeleted(props.job.id);
          } catch (error) {
            const msg = error.response?.data?.message || "خطا در حذف آگهی";
            Swal.fire('خطا', msg, 'error');
            console.error("Error deleting job post:", error);
          }
        }
      };

      return { editJobPost, confirmDelete };
    },
    computed: {
      employmentTypeFa() {
        const map = { FullTime: "تمام وقت", PartTime: "پاره وقت", Remote: "دورکاری" };
        return map[this.job.employmentType] || "نامشخص";
      },
      translatedStatus() {
        const map = { Approved: "تایید شده", UnderReview: "در حال بررسی", Rejected: "رد شده" };
        return map[this.job.status] || "نامشخص";
      },
      statusIcon() {
        const map = { Approved: "bi bi-check-circle", UnderReview: "bi bi-clock", Rejected: "bi bi-x-circle" };
        return map[this.job.status];
      },
      statusClass() {
        const map = { Approved: "job-status status-approved", UnderReview: "job-status status-pending", Rejected: "job-status status-rejected" };
        return map[this.job.status] || "job-status";
      }
    }
  };
</script>
