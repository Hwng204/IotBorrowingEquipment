import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { EquipmentService } from '../../../core/services/equipment';

@Component({
  selector: 'app-student-equipment-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './equipment-list.html',
  styleUrls: []
})
export class EquipmentListComponent implements OnInit {
  allEquipmentTypes: any[] = [];
  equipmentTypes: any[] = [];
  categories: any[] = [];
  selectedCategoryId: number = 0;
  searchTerm = '';
  isLoading = true;

  constructor(
    private equipmentService: EquipmentService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.loadCategories();
    this.loadEquipmentTypes();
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
    this.isLoading = true;
    this.cdr.detectChanges();

    // Fetch all equipment types ONCE for instant in-memory search & filtering
    this.equipmentService.getEquipmentTypes(0, '').subscribe({
      next: (data) => {
        this.allEquipmentTypes = data || [];
        this.applyFilter();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi tải loại thiết bị:', err);
        this.allEquipmentTypes = [];
        this.equipmentTypes = [];
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onSearch(): void {
    this.applyFilter();
  }

  applyFilter(): void {
    let result = [...this.allEquipmentTypes];

    if (this.selectedCategoryId && Number(this.selectedCategoryId) > 0) {
      result = result.filter(t => t.categoryId === Number(this.selectedCategoryId));
    }

    if (this.searchTerm && this.searchTerm.trim()) {
      const keyword = this.searchTerm.trim().toLowerCase();
      result = result.filter(t => {
        const nameMatch = t.name && t.name.toLowerCase().includes(keyword);
        const codeMatch = t.code && t.code.toLowerCase().includes(keyword);
        const categoryCodeMatch = t.categoryCode && t.categoryCode.toLowerCase().includes(keyword);
        const fullCodeMatch = `${t.categoryCode}-${t.code}`.toLowerCase().includes(keyword);
        const descMatch = t.description && t.description.toLowerCase().includes(keyword);
        const specMatch = t.specification && t.specification.toLowerCase().includes(keyword);
        return nameMatch || codeMatch || categoryCodeMatch || fullCodeMatch || descMatch || specMatch;
      });
    }

    this.equipmentTypes = result;
    this.cdr.detectChanges();
  }

  goToCreateBorrowRequest(type?: any): void {
    if (type && type.id) {
      this.router.navigate(['/student/borrow-request'], { queryParams: { typeId: type.id } });
    } else {
      this.router.navigate(['/student/borrow-request']);
    }
  }
}
