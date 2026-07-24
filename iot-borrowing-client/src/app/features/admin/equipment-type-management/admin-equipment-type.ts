import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { EquipmentService } from '../../../core/services/equipment';
import { environment } from '../../../../environments/environment.development';

@Component({
  selector: 'app-admin-equipment-type',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-equipment-type.html',
  styleUrls: ['./admin-equipment-type.css']
})
export class AdminEquipmentTypeComponent implements OnInit {
  equipmentTypes: any[] = [];
  categories: any[] = [];
  selectedCategoryId: number = 0;
  searchTerm = '';
  isLoading = true;

  // Pagination (Phân trang 10 mẫu / trang)
  currentPage = 1;
  pageSize = 10;

  // Create / Edit EquipmentType Modal
  showTypeModal = false;
  editingType: any = null;
  typeForm = {
    categoryId: 0,
    code: '',
    name: '',
    description: '',
    image: '',
    specification: ''
  };
  isTypeSaving = false;
  typeError = '';

  // Local Upload State
  isUploadingImage = false;
  uploadStatusMessage = '';

  // Delete EquipmentType Modal
  showDeleteModal = false;
  deletingType: any = null;
  isDeleting = false;
  deleteError = '';

  constructor(
    private equipmentService: EquipmentService,
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadCategories();
    this.loadEquipmentTypes();
  }

  loadCategories(): void {
    this.equipmentService.getCategories().subscribe({
      next: (data) => {
        this.categories = data || [];
        if (this.categories.length > 0 && !this.typeForm.categoryId) {
          this.typeForm.categoryId = this.categories[0].id;
        }
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Lỗi khi tải danh mục:', err)
    });
  }

  loadEquipmentTypes(): void {
    this.isLoading = true;
    this.cdr.detectChanges();

    this.equipmentService.getEquipmentTypes(this.selectedCategoryId, this.searchTerm).subscribe({
      next: (data) => {
        this.equipmentTypes = data || [];
        this.currentPage = 1;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi khi tải danh sách mẫu thiết bị:', err);
        this.equipmentTypes = [];
        this.currentPage = 1;
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onSearch(): void {
    this.loadEquipmentTypes();
  }

  // --- Getter Phân Trang Gọn Đẹp Với Dấu ... ---
  get pagedEquipmentTypes(): any[] {
    const start = (this.currentPage - 1) * this.pageSize;
    return this.equipmentTypes.slice(start, start + this.pageSize);
  }

  get totalPages(): number {
    return Math.ceil(this.equipmentTypes.length / this.pageSize) || 1;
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

  openCreateTypeModal(): void {
    this.editingType = null;
    this.typeForm = {
      categoryId: this.categories.length > 0 ? this.categories[0].id : 0,
      code: '',
      name: '',
      description: '',
      image: '',
      specification: ''
    };
    this.typeError = '';
    this.uploadStatusMessage = '';
    this.showTypeModal = true;
  }

  openEditTypeModal(type: any): void {
    this.editingType = type;
    this.typeForm = {
      categoryId: type.categoryId,
      code: type.code || '',
      name: type.name || '',
      description: type.description || '',
      image: type.image || '',
      specification: type.specification || ''
    };
    this.typeError = '';
    this.uploadStatusMessage = '';
    this.showTypeModal = true;
  }

  closeTypeModal(): void {
    this.showTypeModal = false;
    this.editingType = null;
    this.typeError = '';
    this.uploadStatusMessage = '';
  }

  getSelectedCategoryCode(): string {
    const cat = this.categories.find(c => c.id === Number(this.typeForm.categoryId));
    return cat ? (cat.code || 'CAT') : 'CAT';
  }

  onFileSelected(event: any): void {
    const file: File = event.target.files[0];
    if (!file) return;

    if (!file.type.startsWith('image/')) {
      this.typeError = 'Vui lòng chọn file hình ảnh hợp lệ (.png, .jpg, .jpeg, .webp, .gif).';
      return;
    }

    this.isUploadingImage = true;
    this.uploadStatusMessage = 'Đang tải ảnh lên Server...';
    this.typeError = '';
    this.cdr.detectChanges();

    const formData = new FormData();
    formData.append('file', file);

    const uploadUrl = `${environment.apiUrl}/upload/image`;

    this.http.post<any>(uploadUrl, formData).subscribe({
      next: (response) => {
        this.isUploadingImage = false;
        if (response && response.url) {
          this.typeForm.image = response.url;
          this.uploadStatusMessage = 'Đã tải và lưu ảnh thành công trên Server!';
        } else {
          this.typeError = 'Không nhận được URL ảnh từ Server.';
        }
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.isUploadingImage = false;
        this.typeError = err.error?.message || 'Lỗi khi lưu ảnh lên Server!';
        this.cdr.detectChanges();
      }
    });
  }

  clearImage(): void {
    this.typeForm.image = '';
    this.uploadStatusMessage = '';
  }

  onSaveType(): void {
    if (!this.typeForm.code.trim()) {
      this.typeError = 'Mã mẫu thiết bị không được để trống (ví dụ: NN cho cảm biến nhiệt, ARD cho Arduino...).';
      return;
    }
    if (!this.typeForm.name.trim()) {
      this.typeError = 'Tên mẫu thiết bị không được để trống.';
      return;
    }
    if (!this.typeForm.categoryId) {
      this.typeError = 'Vui lòng chọn danh mục cho mẫu thiết bị.';
      return;
    }

    this.isTypeSaving = true;
    this.typeError = '';

    if (this.editingType) {
      this.equipmentService.updateEquipmentType(this.editingType.id, this.typeForm).subscribe({
        next: () => {
          this.isTypeSaving = false;
          this.closeTypeModal();
          this.loadEquipmentTypes();
        },
        error: (err) => {
          this.isTypeSaving = false;
          this.typeError = err.error?.message || 'Cập nhật mẫu thiết bị thất bại!';
          this.cdr.detectChanges();
        }
      });
    } else {
      this.equipmentService.createEquipmentType(this.typeForm).subscribe({
        next: () => {
          this.isTypeSaving = false;
          this.closeTypeModal();
          this.loadEquipmentTypes();
        },
        error: (err) => {
          this.isTypeSaving = false;
          this.typeError = err.error?.message || 'Tạo mẫu thiết bị thất bại!';
          this.cdr.detectChanges();
        }
      });
    }
  }

  openDeleteTypeModal(type: any): void {
    this.deletingType = type;
    this.deleteError = '';
    this.showDeleteModal = true;
  }

  closeDeleteTypeModal(): void {
    this.showDeleteModal = false;
    this.deletingType = null;
    this.deleteError = '';
  }

  onConfirmDeleteType(): void {
    if (!this.deletingType) return;
    this.isDeleting = true;
    this.deleteError = '';

    this.equipmentService.deleteEquipmentType(this.deletingType.id).subscribe({
      next: () => {
        this.isDeleting = false;
        this.closeDeleteTypeModal();
        this.loadEquipmentTypes();
      },
      error: (err) => {
        this.isDeleting = false;
        this.deleteError = err.error?.message || 'Không thể xóa mẫu thiết bị này!';
        this.cdr.detectChanges();
      }
    });
  }
}
