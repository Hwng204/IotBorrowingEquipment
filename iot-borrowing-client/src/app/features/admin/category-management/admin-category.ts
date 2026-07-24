import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EquipmentService } from '../../../core/services/equipment';

@Component({
  selector: 'app-admin-category',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-category.html',
  styleUrls: ['./admin-category.css']
})
export class AdminCategoryComponent implements OnInit {
  categories: any[] = [];
  isLoading = true;

  // Phân trang (10 danh mục / trang)
  currentPage = 1;
  pageSize = 10;

  // Create / Edit Category Modal
  showCategoryModal = false;
  editingCategory: any = null;
  categoryForm = {
    code: '',
    name: '',
    description: ''
  };
  isCategorySaving = false;
  categoryError = '';

  // Delete Category Modal
  showDeleteCategoryModal = false;
  deletingCategory: any = null;
  isDeletingCategory = false;
  deleteCategoryError = '';

  constructor(
    private equipmentService: EquipmentService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.isLoading = true;
    this.cdr.detectChanges();

    this.equipmentService.getCategories().subscribe({
      next: (data) => {
        this.categories = data || [];
        this.currentPage = 1;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi khi tải danh mục:', err);
        this.categories = [];
        this.currentPage = 1;
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // --- Getter Phân Trang Gọn Đẹp Với Dấu ... ---
  get pagedCategories(): any[] {
    const start = (this.currentPage - 1) * this.pageSize;
    return this.categories.slice(start, start + this.pageSize);
  }

  get totalPages(): number {
    return Math.ceil(this.categories.length / this.pageSize) || 1;
  }

  get visiblePages(): (number | string)[] {
    const total = this.totalPages;
    const current = this.currentPage;
    const delta = 2;

    if (total <= 7) {
      return Array.from({ length: total }, (_, i) => i + 1);
    }

    const pages: (number | string)[] = [];
    pages.push(1);

    if (current - delta > 2) {
      pages.push('...');
    }

    const start = Math.max(2, current - delta);
    const end = Math.min(total - 1, current + delta);

    for (let i = start; i <= end; i++) {
      pages.push(i);
    }

    if (current + delta < total - 1) {
      pages.push('...');
    }

    pages.push(total);

    return pages;
  }

  goToPage(page: number | string): void {
    if (typeof page === 'number' && page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
      this.cdr.detectChanges();
    }
  }

  openCreateCategoryModal(): void {
    this.editingCategory = null;
    this.categoryForm = { code: '', name: '', description: '' };
    this.categoryError = '';
    this.showCategoryModal = true;
  }

  openEditCategoryModal(cat: any): void {
    this.editingCategory = cat;
    this.categoryForm = {
      code: cat.code || '',
      name: cat.name || '',
      description: cat.description || ''
    };
    this.categoryError = '';
    this.showCategoryModal = true;
  }

  closeCategoryModal(): void {
    this.showCategoryModal = false;
    this.editingCategory = null;
    this.categoryError = '';
  }

  onSaveCategory(): void {
    if (!this.categoryForm.code.trim()) {
      this.categoryError = 'Mã danh mục không được để trống (ví dụ: SS, MCU, ACT...).';
      return;
    }
    if (!this.categoryForm.name.trim()) {
      this.categoryError = 'Tên danh mục không được để trống.';
      return;
    }

    this.isCategorySaving = true;
    this.categoryError = '';

    if (this.editingCategory) {
      this.equipmentService.updateCategory(this.editingCategory.id, this.categoryForm).subscribe({
        next: () => {
          this.isCategorySaving = false;
          this.closeCategoryModal();
          this.loadCategories();
        },
        error: (err) => {
          this.isCategorySaving = false;
          this.categoryError = err.error?.message || 'Cập nhật danh mục thất bại!';
          this.cdr.detectChanges();
        }
      });
    } else {
      this.equipmentService.createCategory(this.categoryForm).subscribe({
        next: () => {
          this.isCategorySaving = false;
          this.closeCategoryModal();
          this.loadCategories();
        },
        error: (err) => {
          this.isCategorySaving = false;
          this.categoryError = err.error?.message || 'Tạo danh mục mới thất bại!';
          this.cdr.detectChanges();
        }
      });
    }
  }

  openDeleteCategoryModal(cat: any): void {
    this.deletingCategory = cat;
    this.deleteCategoryError = '';
    this.showDeleteCategoryModal = true;
  }

  closeDeleteCategoryModal(): void {
    this.showDeleteCategoryModal = false;
    this.deletingCategory = null;
    this.deleteCategoryError = '';
  }

  onConfirmDeleteCategory(): void {
    if (!this.deletingCategory) return;
    this.isDeletingCategory = true;
    this.deleteCategoryError = '';

    this.equipmentService.deleteCategory(this.deletingCategory.id).subscribe({
      next: () => {
        this.isDeletingCategory = false;
        this.closeDeleteCategoryModal();
        this.loadCategories();
      },
      error: (err) => {
        this.isDeletingCategory = false;
        this.deleteCategoryError = err.error?.message || 'Không thể xóa danh mục này!';
        this.cdr.detectChanges();
      }
    });
  }
}
