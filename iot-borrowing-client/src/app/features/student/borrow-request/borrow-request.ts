import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { EquipmentService } from '../../../core/services/equipment';
import { BorrowRequestService } from '../../../core/services/borrow-request';
import { ToastService } from '../../../core/services/toast';
import { environment } from '../../../../environments/environment.development';

@Component({
  selector: 'app-student-borrow-request',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './borrow-request.html',
  styleUrls: []
})
export class BorrowRequestComponent implements OnInit {
  studentProfile: any = {
    fullName: '',
    codeIdentify: '',
    email: '',
    role: ''
  };

  planReturnDate = '';
  equipmentTypes: any[] = [];
  isLoadingTypes = true;

  // Selected Cart Items
  cart: { equipmentTypeId: number, name: string, code: string, quantity: number, max: number }[] = [];
  selectedTypeId: number = 0;
  selectedQuantity: number = 1;
  isSubmitting = false;

  constructor(
    private http: HttpClient,
    private equipmentService: EquipmentService,
    private borrowService: BorrowRequestService,
    private router: Router,
    private route: ActivatedRoute,
    private toast: ToastService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.setDefaultPlanReturnDate();
    this.loadUserProfile();
    this.loadEquipmentTypes();
  }

  setDefaultPlanReturnDate(): void {
    const targetDate = new Date();
    targetDate.setDate(targetDate.getDate() + 7);
    this.planReturnDate = targetDate.toISOString().split('T')[0];
  }

  loadUserProfile(): void {
    this.http.get<any>(`${environment.apiUrl}/users/profile`).subscribe({
      next: (user) => {
        this.studentProfile = user;
        this.cdr.detectChanges();
      },
      error: () => {
        this.studentProfile.fullName = localStorage.getItem('fullName') || 'Sinh viên';
        this.studentProfile.codeIdentify = localStorage.getItem('codeIdentify') || 'HE180000';
        this.studentProfile.email = localStorage.getItem('email') || 'student@fpt.edu.vn';
        this.studentProfile.role = localStorage.getItem('role') || 'User';
        this.cdr.detectChanges();
      }
    });
  }

  loadEquipmentTypes(): void {
    this.isLoadingTypes = true;
    this.cdr.detectChanges();

    this.equipmentService.getEquipmentTypes(0, '').subscribe({
      next: (types) => {
        this.equipmentTypes = types || [];
        this.isLoadingTypes = false;

        // Auto pre-select if query parameter typeId is passed
        this.route.queryParams.subscribe(params => {
          const typeId = params['typeId'];
          if (typeId) {
            this.selectedTypeId = Number(typeId);
            this.addToCart();
          }
        });

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi tải loại thiết bị:', err);
        this.equipmentTypes = [];
        this.isLoadingTypes = false;
        this.cdr.detectChanges();
      }
    });
  }

  addToCart(): void {
    if (!this.selectedTypeId || this.selectedTypeId === 0) {
      this.toast.showError('Vui lòng chọn mẫu thiết bị cần mượn!');
      return;
    }

    const type = this.equipmentTypes.find(t => t.id === Number(this.selectedTypeId));
    if (!type) return;

    if (type.availableCount <= 0) {
      this.toast.showError(`Mẫu thiết bị "${type.name}" hiện tại đã bị mượn hết trong kho!`);
      return;
    }

    if (this.selectedQuantity > type.availableCount) {
      this.toast.showError(`Số lượng khả dụng trong kho chỉ còn ${type.availableCount} con!`);
      return;
    }

    const existing = this.cart.find(c => c.equipmentTypeId === type.id);
    if (existing) {
      if (existing.quantity + this.selectedQuantity > type.availableCount) {
        this.toast.showError(`Tổng số lượng đăng ký mượn vượt quá số lượng kho (${type.availableCount} con)!`);
        return;
      }
      existing.quantity += this.selectedQuantity;
    } else {
      this.cart.push({
        equipmentTypeId: type.id,
        name: type.name,
        code: `${type.categoryCode}-${type.code}`,
        quantity: this.selectedQuantity,
        max: type.availableCount
      });
    }

    this.selectedTypeId = 0;
    this.selectedQuantity = 1;
    this.cdr.detectChanges();
  }

  removeFromCart(index: number): void {
    this.cart.splice(index, 1);
    this.cdr.detectChanges();
  }

  goBack(): void {
    this.router.navigate(['/student/equipment-list']);
  }

  submitRequest(): void {
    if (!this.planReturnDate) {
      this.toast.showError('Vui lòng chọn ngày hẹn trả dự kiến!');
      return;
    }

    if (this.cart.length === 0) {
      this.toast.showError('Danh sách thiết bị mượn đang trống! Vui lòng chọn ít nhất 1 món.');
      return;
    }

    this.isSubmitting = true;
    this.cdr.detectChanges();

    const firstItem = this.cart[0];
    const payload = {
      equipmentTypeId: firstItem.equipmentTypeId,
      planReturnDate: new Date(this.planReturnDate).toISOString()
    };

    this.borrowService.create(payload).subscribe({
      next: (res) => {
        this.isSubmitting = false;
        this.toast.showSuccess(`Đã tạo thành công phiếu mượn thiết bị! Mã đơn #${res.id}.`);
        this.router.navigate(['/student/history']);
      },
      error: (err) => {
        this.isSubmitting = false;
        this.toast.showError('Tạo phiếu mượn thất bại: ' + (err.error?.message || err.message));
        this.cdr.detectChanges();
      }
    });
  }
}
