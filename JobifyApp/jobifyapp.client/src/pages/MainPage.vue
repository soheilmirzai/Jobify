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
      <form>
        <div class="row g-3">
          <div class="col-md-4">
            <label for="jobTitle" class="form-label">عنوان شغلی</label>
            <input type="text" class="form-control" id="jobTitle" placeholder="مثلا: توسعه دهنده فرانت‌اند">
          </div>
          <div class="col-md-3">
            <label for="jobCategory" class="form-label">دسته شغلی</label>
            <select class="form-select" id="jobCategory">
              <option selected>همه دسته‌ها</option>
              <option>توسعه نرم‌افزار</option>
              <option>طراحی و گرافیک</option>
              <option>بازاریابی و فروش</option>
              <option>مالی و حسابداری</option>
              <option>مدیریت</option>
            </select>
          </div>
          <div class="col-md-3">
            <label for="salaryRange" class="form-label">بازه حقوق (تومان)</label>
            <select class="form-select" id="salaryRange">
              <option selected>همه بازه‌ها</option>
              <option>تا ۵ میلیون</option>
              <option>۵ تا ۱۰ میلیون</option>
              <option>۱۰ تا ۱۵ میلیون</option>
              <option>۱۵ تا ۲۰ میلیون</option>
              <option>بیش از ۲۰ میلیون</option>
            </select>
          </div>
          <div class="col-md-2">
            <label for="cooperationType" class="form-label">نوع همکاری</label>
            <select class="form-select" id="cooperationType">
              <option selected>همه انواع</option>
              <option>تمام وقت</option>
              <option>پاره وقت</option>
              <option>دورکاری</option>
              <option>پروژه‌ای</option>
            </select>
          </div>
          <div class="col-12 mt-4">
            <button type="submit" class="btn btn-primary">
              <i class="bi bi-search me-2"></i>
              جستجو
            </button>
            <button type="reset" class="btn btn-outline-secondary me-2">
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
        <!-- Job Card 1 -->
        <div class="col-lg-6 animate-fade-in delay-1">
          <div class="job-card">
            <div class="job-header">
              <div class="job-category-side">
                <span class="job-category">توسعه نرم‌افزار</span>
                <span class="job-status status-pending">در حال بررسی</span>
              </div>
              <img src="https://cdn.pixabay.com/photo/2017/01/08/21/11/logo-1964128_1280.png" alt="Company Logo" class="company-logo">
              <div class="job-info">
                <h3 class="job-title">توسعه دهنده فرانت‌اند</h3>
                <p class="company-name-small">شرکت فناوری اطلاعات نوآوران</p>
              </div>
            </div>
            <div class="job-details">
              <div class="job-meta">
                <div class="meta-item">
                  <i class="bi bi-geo-alt"></i>
                  <span>تهران</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-cash"></i>
                  <span>۱۲-۱۸ میلیون تومان</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-clock"></i>
                  <span>تمام وقت</span>
                </div>
              </div>
              <button class="btn-apply">ارسال رزومه</button>
            </div>
          </div>
        </div>

        <!-- Job Card 2 -->
        <div class="col-lg-6 animate-fade-in delay-2">
          <div class="job-card">
            <div class="job-header">
              <div class="job-category-side">
                <span class="job-category">طراحی و گرافیک</span>
                <span class="job-status status-approved">تایید شده</span>
              </div>
              <img src="https://cdn.pixabay.com/photo/2016/11/07/13/04/yoga-1805784_1280.png" alt="Company Logo" class="company-logo">
              <div class="job-info">
                <h3 class="job-title">طراح UI/UX</h3>
                <p class="company-name-small">استودیو طراحی پیکسل</p>
              </div>
            </div>
            <div class="job-details">
              <div class="job-meta">
                <div class="meta-item">
                  <i class="bi bi-geo-alt"></i>
                  <span>اصفهان</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-cash"></i>
                  <span>۱۰-۱۵ میلیون تومان</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-clock"></i>
                  <span>دورکاری</span>
                </div>
              </div>
              <button class="btn-apply">ارسال رزومه</button>
            </div>
          </div>
        </div>

        <!-- Job Card 3 -->
        <div class="col-lg-6 animate-fade-in delay-1">
          <div class="job-card">
            <div class="job-header">
              <div class="job-category-side">
                <span class="job-category">بازاریابی و فروش</span>
                <span class="job-status status-rejected">رد شده</span>
              </div>
              <img src="https://cdn.pixabay.com/photo/2016/11/18/19/01/paris-1836412_1280.jpg" alt="Company Logo" class="company-logo">
              <div class="job-info">
                <h3 class="job-title">متخصص بازاریابی دیجیتال</h3>
                <p class="company-name-small">آژانس تبلیغاتی آوازه</p>
              </div>
            </div>
            <div class="job-details">
              <div class="job-meta">
                <div class="meta-item">
                  <i class="bi bi-geo-alt"></i>
                  <span>مشهد</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-cash"></i>
                  <span>۸-۱۲ میلیون تومان</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-clock"></i>
                  <span>پاره وقت</span>
                </div>
              </div>
              <button class="btn-apply">ارسال رزومه</button>
            </div>
          </div>
        </div>

        <!-- Job Card 4 -->
        <div class="col-lg-6 animate-fade-in delay-2">
          <div class="job-card">
            <div class="job-header">
              <div class="job-category-side">
                <span class="job-category">مالی و حسابداری</span>
                <span class="job-status status-approved">تایید شده</span>
              </div>
              <img src="https://cdn.pixabay.com/photo/2016/11/18/19/01/paris-1836412_1280.jpg" alt="Company Logo" class="company-logo">
              <div class="job-info">
                <h3 class="job-title">حسابدار ارشد</h3>
                <p class="company-name-small">موسسه حسابداری رایان</p>
              </div>
            </div>
            <div class="job-details">
              <div class="job-meta">
                <div class="meta-item">
                  <i class="bi bi-geo-alt"></i>
                  <span>شیراز</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-cash"></i>
                  <span>۱۵-۲۰ میلیون تومان</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-clock"></i>
                  <span>تمام وقت</span>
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
          <li class="page-item disabled">
            <a class="page-link" href="#" tabindex="-1" aria-disabled="true">قبلی</a>
          </li>
          <li class="page-item active"><a class="page-link" href="#">1</a></li>
          <li class="page-item"><a class="page-link" href="#">2</a></li>
          <li class="page-item"><a class="page-link" href="#">3</a></li>
          <li class="page-item">
            <a class="page-link" href="#">بعدی</a>
          </li>
        </ul>
      </nav>
    </div>
  </section>

</template>
