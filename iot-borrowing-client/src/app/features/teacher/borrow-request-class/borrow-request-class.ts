import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { EquipmentService } from '../../../core/services/equipment';
import { BorrowRequestService } from '../../../core/services/borrow-request';
import { ToastService } from '../../../core/services/toast';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment.development';

@Component({
  selector: 'app-teacher-borrow-request-class',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './borrow-request-class.html',
  styleUrls: []
})
export class BorrowRequestClassComponent implements OnInit {
  teacherName = '';
  teacherCode = '';
  teacherEmail = '';
  planReturnDate = '';
  selectedClassId: number | null = null;
  selectedStudentId: number | null = null;

  classes: any[] = [];
  studentsOfSelectedClass: any[] = [];

  equipments: any[] = [];
  categories: any[] = [];
  
  cart: { categoryName: string, quantity: number, max: number }[] = [];
  selectedCategory = '';
  selectedQuantity = 1;

  constructor(
    private equipmentService: EquipmentService,
    private borrowService: BorrowRequestService,
    private router: Router,
    private toast: ToastService,
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.setDefaultPlanReturnDate();
    this.loadTeacherProfile();
    this.loadClasses();
    this.loadAvailableEquipments();
  }

  setDefaultPlanReturnDate(): void {
    const targetDate = new Date();
    targetDate.setDate(targetDate.getDate() + 7);
    this.planReturnDate = targetDate.toISOString().split('T')[0];
  }

  loadTeacherProfile() {
    this.http.get<any>(`${environment.apiUrl}/users/profile`).subscribe({
      next: (user) => {
        this.teacherName = user.fullName || 'Giảng viên';
        this.teacherCode = user.codeIdentify || 'GV180001';
        this.teacherEmail = user.email || 'teacher@fpt.edu.vn';
        this.cdr.detectChanges();
      },
      error: () => {
        this.teacherName = localStorage.getItem('fullName') || 'Giảng viên';
        this.teacherCode = localStorage.getItem('codeIdentify') || 'GV180001';
        this.teacherEmail = localStorage.getItem('email') || 'teacher@fpt.edu.vn';
        this.cdr.detectChanges();
      }
    });
  }

  loadClasses() {
    this.http.get<any[]>(`${environment.apiUrl}/Classes`).subscribe({
      next: (data) => {
        this.classes = data || [];
        // If classes exist, default selection to first class
        if (this.classes.length > 0) {
          this.selectedClassId = this.classes[0].id;
          this.onClassChange();
        }
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Lỗi tải danh sách lớp học:', err)
    });
  }

  onClassChange() {
    this.selectedStudentId = null;
    if (!this.selectedClassId) {
      this.studentsOfSelectedClass = [];
    } else {
      const cls = this.classes.find(c => c.id === Number(this.selectedClassId));
      this.studentsOfSelectedClass = cls ? (cls.students || []) : [];
    }
    this.cdr.detectChanges();
  }

  loadAvailableEquipments() {
    // Fetch ONLY available equipment items from stock
    this.equipmentService.getAllEquipmentModel(0, 0, '', 'Available').subscribe({
      next: (data) => {
        this.equipments = data || [];
        this.groupCategories();
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi tải danh sách thiết bị khả dụng:', err);
        this.equipments = [];
        this.cdr.detectChanges();
      }
    });
  }

  groupCategories() {
    const grouped = new Map<string, number>();
    this.equipments.forEach(eq => {
      if (eq.status === 'Available') {
        const catName = eq.categoryName || 'Khác';
        grouped.set(catName, (grouped.get(catName) || 0) + 1);
      }
    });
    this.categories = Array.from(grouped.entries()).map(([name, count]) => ({ name, count }));
  }

  addToCart() {
    if (!this.selectedCategory || this.selectedQuantity <= 0) return;
    
    const cat = this.categories.find(c => c.name === this.selectedCategory);
    if (!cat) return;

    if (this.selectedQuantity > cat.count) {
      this.toast.showError(`Trong kho chỉ còn ${cat.count} thiết bị loại này!`);
      return;
    }

    const existing = this.cart.find(c => c.categoryName === this.selectedCategory);
    if (existing) {
      if (existing.quantity + this.selectedQuantity > cat.count) {
        this.toast.showError(`Tổng số lượng vượt quá số lượng trong kho!`);
        return;
      }
      existing.quantity += this.selectedQuantity;
    } else {
      this.cart.push({ categoryName: this.selectedCategory, quantity: this.selectedQuantity, max: cat.count });
    }

    this.selectedCategory = '';
    this.selectedQuantity = 1;
    this.cdr.detectChanges();
  }

  removeFromCart(index: number) {
    this.cart.splice(index, 1);
    this.cdr.detectChanges();
  }

  submitRequest() {
    if (!this.selectedClassId) {
      this.toast.showError('Vui lòng chọn lớp học!');
      return;
    }
    if (!this.selectedStudentId) {
      this.toast.showError('Vui lòng chọn sinh viên chịu trách nhiệm!');
      return;
    }
    if (!this.planReturnDate) {
      this.toast.showError('Vui lòng chọn ngày hẹn trả dự kiến!');
      return;
    }
    if (this.cart.length === 0) {
      this.toast.showError('Danh sách mượn đang trống!');
      return;
    }

    let equipmentIdsToBorrow: number[] = [];
    const availablePool = [...this.equipments.filter(e => e.status === 'Available')];
    
    for (const item of this.cart) {
      const itemsInCat = availablePool.filter(e => (e.categoryName || 'Khác') === item.categoryName);
      if (itemsInCat.length < item.quantity) {
        this.toast.showError(`Không đủ số lượng khả dụng cho loại "${item.categoryName}"!`);
        return;
      }
      for (let i = 0; i < item.quantity; i++) {
        const picked = itemsInCat[i];
        equipmentIdsToBorrow.push(picked.id);
        // Remove picked item from pool to avoid duplicate IDs
        const poolIdx = availablePool.findIndex(e => e.id === picked.id);
        if (poolIdx !== -1) availablePool.splice(poolIdx, 1);
      }
    }

    const requestData = {
      equipmentIds: equipmentIdsToBorrow,
      planReturnDate: new Date(this.planReturnDate).toISOString(),
      classId: Number(this.selectedClassId),
      responsibleStudentId: Number(this.selectedStudentId)
    };

    this.borrowService.create(requestData).subscribe({
      next: () => {
        this.toast.showSuccess('Tạo yêu cầu mượn cho lớp thành công!');
        this.router.navigate(['/teacher/history']);
      },
      error: (err) => {
        this.toast.showError('Có lỗi xảy ra: ' + (err.error?.message || err.message));
        this.cdr.detectChanges();
      }
    });
  }
}
