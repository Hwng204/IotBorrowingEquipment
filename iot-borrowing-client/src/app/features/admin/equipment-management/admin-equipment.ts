import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EquipmentService } from '../../../core/services/equipment';

@Component({
  selector: 'app-admin-equipment',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-equipment.html',
  styleUrls: ['./admin-equipment.css']
})
export class AdminEquipmentComponent implements OnInit {
  equipments: any[] = [];
  equipmentTypes: any[] = [];
  categories: any[] = [];

  searchTerm = '';
  selectedCategoryId: number = 0;
  selectedEquipmentTypeId: number = 0;
  selectedStatusFilter = '';
  isLoading = true;

  // Phân trang (10 thiết bị / trang)
  currentPage = 1;
  pageSize = 10;

  // Bulk Create Equipment Modal
  showBulkModal = false;
  bulk = {
    prefix: '',
    startNumber: 1,
    count: 10,
    name: '',
    categoryId: 0 // EquipmentTypeId
  };
  bulkError = '';
  isBulkSaving = false;

  // Edit Equipment Modal
  showEditModal = false;
  editingEquipment: any = null;
  editForm = {
    name: '',
    assetCode: '',
    categoryId: 0, // EquipmentTypeId
    status: 'Available'
  };
  isEditSaving = false;
  editError = '';

  // Delete Equipment Modal
  showDeleteModal = false;
  deletingEquipment: any = null;
  isDeleting = false;
  deleteError = '';

  constructor(
    private equipmentService: EquipmentService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadCategories();
    this.loadEquipmentTypes();
    this.loadEquipment();
  }

  loadCategories(): void {
    this.equipmentService.getCategories().subscribe({
      next: (data) => {
        this.categories = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Lỗi tải danh mục:', err)
    });
  }

  loadEquipmentTypes(): void {
    this.equipmentService.getEquipmentTypes().subscribe({
      next: (data) => {
        this.equipmentTypes = data || [];
        if (this.equipmentTypes.length > 0 && !this.bulk.categoryId) {
          this.bulk.categoryId = this.equipmentTypes[0].id;
          this.bulk.name = this.equipmentTypes[0].name;
        }
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Lỗi tải mẫu thiết bị:', err)
    });
  }

  get filteredEquipmentTypesForFilter(): any[] {
    if (this.selectedCategoryId > 0) {
      return this.equipmentTypes.filter(t => t.categoryId === Number(this.selectedCategoryId));
    }
    return this.equipmentTypes;
  }

  onCategoryFilterChange(): void {
    this.selectedEquipmentTypeId = 0;
    this.loadEquipment();
  }

  onBulkTypeChange(): void {
    const selectedType = this.equipmentTypes.find(t => t.id === Number(this.bulk.categoryId));
    if (selectedType) {
      this.bulk.name = selectedType.name;
    }
  }

  loadEquipment(): void {
    this.isLoading = true;
    this.cdr.detectChanges();

    this.equipmentService.getAllEquipmentModel(
      this.selectedCategoryId,
      this.selectedEquipmentTypeId,
      this.searchTerm,
      this.selectedStatusFilter
    ).subscribe({
      next: (data) => {
        this.equipments = data || [];
        this.currentPage = 1;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi khi tải danh sách thiết bị:', err);
        this.equipments = [];
        this.currentPage = 1;
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onSearch(): void {
    this.loadEquipment();
  }

  // --- Getter Phân Trang Gọn Đẹp Với Dấu ... ---
  get pagedEquipments(): any[] {
    const start = (this.currentPage - 1) * this.pageSize;
    return this.equipments.slice(start, start + this.pageSize);
  }

  get totalPages(): number {
    return Math.ceil(this.equipments.length / this.pageSize) || 1;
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

  // --- Bulk Create Equipment Modal ---
  openBulkModal(): void {
    this.bulkError = '';
    if (this.equipmentTypes.length > 0) {
      this.bulk.categoryId = this.equipmentTypes[0].id;
      this.bulk.name = this.equipmentTypes[0].name;
    }
    this.showBulkModal = true;
  }

  closeBulkModal(): void {
    this.showBulkModal = false;
    this.bulkError = '';
  }

  onBulkCreate(): void {
    this.bulkError = '';
    if (!this.bulk.name || !this.bulk.name.trim()) {
      this.bulkError = 'Vui lòng nhập tên thiết bị.';
      return;
    }
    if (!this.bulk.categoryId) {
      this.bulkError = 'Vui lòng chọn mẫu thiết bị.';
      return;
    }
    if (this.bulk.count < 1 || this.bulk.count > 100) {
      this.bulkError = 'Số lượng thiết bị mỗi lần thêm phải từ 1 đến 100.';
      return;
    }

    this.isBulkSaving = true;
    this.equipmentService.bulkCreate(this.bulk).subscribe({
      next: () => {
        this.isBulkSaving = false;
        this.closeBulkModal();
        this.loadEquipment();
        this.loadEquipmentTypes();
      },
      error: (err) => {
        this.isBulkSaving = false;
        this.bulkError = err.error?.message || err.error?.title || 'Đã có lỗi xảy ra khi tạo thiết bị!';
        this.cdr.detectChanges();
      }
    });
  }

  getSelectedEquipmentTypeCodePreview(): string {
    const type = this.equipmentTypes.find(t => t.id === Number(this.bulk.categoryId));
    if (type) {
      const catCode = type.categoryCode || 'CAT';
      const typeCode = type.code || 'TYP';
      return `${catCode}-${typeCode}-001, ${catCode}-${typeCode}-002, ${catCode}-${typeCode}-003...`;
    }
    return 'SS-NN-001, SS-NN-002...';
  }

  // --- Edit Equipment Modal ---
  openEditModal(eq: any): void {
    this.editingEquipment = eq;
    this.editForm = {
      name: eq.name || '',
      assetCode: eq.assetCode || '',
      categoryId: eq.equipmentTypeId || (this.equipmentTypes.length > 0 ? this.equipmentTypes[0].id : 0),
      status: eq.status || 'Available'
    };
    this.editError = '';
    this.showEditModal = true;
  }

  closeEditModal(): void {
    this.showEditModal = false;
    this.editingEquipment = null;
    this.editError = '';
  }

  onSaveEdit(): void {
    if (!this.editingEquipment) return;
    this.editError = '';

    if (!this.editForm.name.trim()) {
      this.editError = 'Tên thiết bị không được để trống.';
      return;
    }
    if (!this.editForm.assetCode.trim()) {
      this.editError = 'Mã thiết bị (Asset Code) không được để trống.';
      return;
    }

    this.isEditSaving = true;
    this.equipmentService.updateEquipment(this.editingEquipment.id, this.editForm).subscribe({
      next: () => {
        this.isEditSaving = false;
        this.closeEditModal();
        this.loadEquipment();
      },
      error: (err) => {
        this.isEditSaving = false;
        this.editError = err.error?.message || 'Cập nhật thất bại. Vui lòng thử lại!';
        this.cdr.detectChanges();
      }
    });
  }

  // --- Delete Equipment Modal ---
  openDeleteModal(eq: any): void {
    this.deletingEquipment = eq;
    this.deleteError = '';
    this.showDeleteModal = true;
  }

  closeDeleteModal(): void {
    this.showDeleteModal = false;
    this.deletingEquipment = null;
    this.deleteError = '';
  }

  onConfirmDelete(): void {
    if (!this.deletingEquipment) return;

    this.isDeleting = true;
    this.deleteError = '';

    this.equipmentService.deleteEquipment(this.deletingEquipment.id).subscribe({
      next: () => {
        this.isDeleting = false;
        this.closeDeleteModal();
        this.loadEquipment();
        this.loadEquipmentTypes();
      },
      error: (err) => {
        this.isDeleting = false;
        this.deleteError = err.error?.message || 'Không thể xóa thiết bị này (có thể thiết bị đã phát sinh dữ liệu mượn trả).';
        this.cdr.detectChanges();
      }
    });
  }
}
