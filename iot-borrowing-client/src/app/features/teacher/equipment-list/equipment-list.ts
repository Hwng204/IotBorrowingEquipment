import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { EquipmentService } from '../../../core/services/equipment';

@Component({
  selector: 'app-teacher-equipment-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './equipment-list.html',
  styleUrls: []
})
export class EquipmentListComponent implements OnInit {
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

    this.equipmentService.getEquipmentTypes(this.selectedCategoryId, this.searchTerm).subscribe({
      next: (data) => {
        this.equipmentTypes = data || [];
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi tải danh sách mẫu thiết bị:', err);
        this.equipmentTypes = [];
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onSearch(): void {
    this.loadEquipmentTypes();
  }

  goToPersonalRequest() {
    this.router.navigate(['/teacher/borrow-request-personal']);
  }

  goToClassRequest() {
    this.router.navigate(['/teacher/borrow-request-class']);
  }
}
