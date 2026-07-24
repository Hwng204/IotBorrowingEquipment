import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EquipmentService } from '../../../core/services/equipment';

@Component({
  selector: 'app-equipment-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './equipment-list.html',
  styleUrls: ['./equipment-list.css']
})
export class EquipmentComponent implements OnInit {
  allEquipments: any[] = [];
  equipments: any[] = [];
  categories: any[] = [];
  searchTerm = '';
  selectedCategoryFilter = '';
  selectedStatusFilter = '';
  isLoading = false;

  // Modal cập nhật trạng thái của Staff
  showStatusModal = false;
  selectedEquipment: any = null;
  newStatus = 'Available';
  isUpdating = false;
  updateError = '';

  constructor(
    private equipmentService: EquipmentService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadCategories();
    this.loadEquipment();
  }

  loadCategories(): void {
    this.equipmentService.getCategories().subscribe({
      next: (data) => {
        this.categories = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Lỗi khi tải danh mục:', err)
    });
  }

  loadEquipment(): void {
    this.isLoading = true;
    this.cdr.detectChanges();

    // Fetch all equipment items ONCE for instant in-memory search & filtering (0ms latency)
    this.equipmentService.getAllEquipmentModel().subscribe({
      next: (data) => {
        this.allEquipments = data.value || data || [];
        this.applyFilter();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi khi tải danh sách thiết bị:', err);
        this.allEquipments = [];
        this.equipments = [];
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onSearch(): void {
    this.applyFilter();
  }

  applyFilter(): void {
    let result = [...this.allEquipments];

    if (this.selectedCategoryFilter && Number(this.selectedCategoryFilter) > 0) {
      result = result.filter(e => e.categoryId === Number(this.selectedCategoryFilter));
    }

    if (this.selectedStatusFilter) {
      result = result.filter(e => e.status === this.selectedStatusFilter);
    }

    if (this.searchTerm && this.searchTerm.trim()) {
      const keyword = this.searchTerm.trim().toLowerCase();
      result = result.filter(e => {
        const nameMatch = e.name && e.name.toLowerCase().includes(keyword);
        const codeMatch = e.assetCode && e.assetCode.toLowerCase().includes(keyword);
        const categoryMatch = e.categoryName && e.categoryName.toLowerCase().includes(keyword);
        return nameMatch || codeMatch || categoryMatch;
      });
    }

    this.equipments = result;
    this.cdr.detectChanges();
  }

  getStatusText(status: string): string {
    switch (status) {
      case 'Available': return 'Sẵn Có';
      case 'Borrowed': return 'Đang Cho Mượn';
      case 'Maintenance': return 'Đang Bảo Trì / Hỏng';
      case 'Reserved': return 'Đã Giữ Chỗ';
      case 'Lost': return 'Thất Lạc / Mất';
      case 'Disabled': return 'Khóa / Tắt';
      default: return status || 'Sẵn Có';
    }
  }

  openStatusModal(eq: any): void {
    this.selectedEquipment = eq;
    this.newStatus = eq.status || 'Available';
    this.updateError = '';
    this.showStatusModal = true;
    this.cdr.detectChanges();
  }

  closeStatusModal(): void {
    this.showStatusModal = false;
    this.selectedEquipment = null;
    this.updateError = '';
    this.cdr.detectChanges();
  }

  onSaveStatus(): void {
    if (!this.selectedEquipment) return;
    this.isUpdating = true;
    this.updateError = '';
    this.cdr.detectChanges();

    this.equipmentService.updateStatus(this.selectedEquipment.id, this.newStatus).subscribe({
      next: () => {
        this.isUpdating = false;
        this.closeStatusModal();
        this.loadEquipment();
      },
      error: (err) => {
        this.isUpdating = false;
        this.updateError = err.error?.message || 'Cập nhật trạng thái thất bại!';
        this.cdr.detectChanges();
      }
    });
  }
}