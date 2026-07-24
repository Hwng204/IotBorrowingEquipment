import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { BorrowRequestService } from '../../../core/services/borrow-request';
import { ReturnService } from '../../../core/services/return.service';
import { ToastService } from '../../../core/services/toast';

@Component({
  selector: 'app-request-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './request-management.html',
  styleUrls: []
})
export class RequestManagementComponent implements OnInit {
  requests: any[] = [];
  statusFilter = '';
  isLoading = true;

  selectedReq: any = null;
  returningReq: any = null;
  returnDto: any = null;

  // Custom Confirm Modal State
  confirmModal: { type: 'approve' | 'reject', id: number } | null = null;
  isProcessingAction = false;

  constructor(
    private borrowService: BorrowRequestService,
    private returnService: ReturnService,
    private toast: ToastService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.load();
  }

  load() {
    this.isLoading = true;
    this.cdr.detectChanges();

    this.borrowService.getAll(this.statusFilter).subscribe({
      next: (data) => {
        this.requests = data || [];
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi tải danh sách đơn mượn:', err);
        this.requests = [];
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  openDetailModal(req: any): void {
    this.selectedReq = req;
    this.cdr.detectChanges();
  }

  promptApprove(id: number): void {
    this.confirmModal = { type: 'approve', id };
    this.cdr.detectChanges();
  }

  promptReject(id: number): void {
    this.confirmModal = { type: 'reject', id };
    this.cdr.detectChanges();
  }

  executeConfirmAction(): void {
    if (!this.confirmModal || this.isProcessingAction) return;

    const { type, id } = this.confirmModal;
    this.isProcessingAction = true;
    this.cdr.detectChanges();

    if (type === 'approve') {
      this.returnService.approve(id).subscribe({
        next: () => {
          this.isProcessingAction = false;
          this.confirmModal = null;
          this.selectedReq = null;
          this.toast.showSuccess(`Đã duyệt thành công phiếu mượn #${id}!`);
          this.load();
        },
        error: (err) => {
          this.isProcessingAction = false;
          this.toast.showError("Duyệt thất bại: " + (err.error?.message || err.message));
          this.cdr.detectChanges();
        }
      });
    } else if (type === 'reject') {
      this.returnService.reject(id).subscribe({
        next: () => {
          this.isProcessingAction = false;
          this.confirmModal = null;
          this.selectedReq = null;
          this.toast.showSuccess(`Đã từ chối phiếu mượn #${id}!`);
          this.load();
        },
        error: (err) => {
          this.isProcessingAction = false;
          this.toast.showError("Từ chối thất bại: " + (err.error?.message || err.message));
          this.cdr.detectChanges();
        }
      });
    }
  }

  openReturnModal(req: any) {
    this.returningReq = req;
    this.returnDto = {
      actualReturnDate: new Date().toISOString().slice(0, 16),
      details: req.details.map((d: any) => ({
        equipmentId: d.equipmentId,
        returnCondition: 'Good',
        note: ''
      }))
    };
    this.cdr.detectChanges();
  }

  getEqTypeName(id: number): string {
    const detail = this.returningReq?.details.find((d: any) => d.equipmentId === id);
    return detail ? (detail.equipmentTypeName || detail.equipmentName) : 'Mẫu thiết bị';
  }

  getAssetCode(id: number): string {
    const detail = this.returningReq?.details.find((d: any) => d.equipmentId === id);
    return detail ? (detail.assetCode || ('ID ' + id)) : 'N/A';
  }

  getStatusText(status: string): string {
    switch (status) {
      case 'Pending': return 'Chờ Duyệt';
      case 'Approved': return 'Đang Mượn';
      case 'Completed': return 'Đã Hoàn Thành Trả';
      case 'Overdue': return 'Quá Hạn';
      case 'Rejected': return 'Bị Từ Chối';
      case 'Cancelled': return 'Đã Hủy';
      default: return status || 'Chờ Duyệt';
    }
  }

  getConditionText(condition: string): string {
    switch (condition) {
      case 'Good': return 'Tốt / Bình Thường';
      case 'Damaged': return 'Hỏng Hóc';
      case 'Lost': return 'Thất Lạc';
      case 'Available': return 'Sẵn Có';
      case 'Borrowed': return 'Đang Mượn';
      case 'Reserved': return 'Đã Giữ Chỗ';
      default: return condition || 'Tốt / Bình Thường';
    }
  }

  processReturn() {
    this.returnService.returnEquipment(this.returningReq.id, this.returnDto).subscribe({
      next: () => {
        this.toast.showSuccess("Đã xác nhận nhận trả thiết bị thành công!");
        this.returningReq = null;
        this.load();
      },
      error: err => this.toast.showError("Thất bại: " + (err.error?.message || err.message))
    });
  }
}
