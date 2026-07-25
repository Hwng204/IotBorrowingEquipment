import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ReportService } from '../../../core/services/report.service';
import { ReturnService } from '../../../core/services/return.service';
import { ToastService } from '../../../core/services/toast';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class DashboardComponent implements OnInit {
  stats: any = null;
  isLoading = true;

  // Penalty Modal State
  selectedOverdueItem: any = null;
  penaltyReason = '';
  penaltyDays = 14;
  isSubmittingPenalty = false;

  constructor(
    private reportService: ReportService,
    private returnService: ReturnService,
    private toast: ToastService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadStaffStats();
  }

  loadStaffStats(): void {
    this.isLoading = true;
    this.cdr.detectChanges();

    this.reportService.getStaffDashboardStats().subscribe({
      next: (data) => {
        this.stats = data;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi khi tải thống kê Staff:', err);
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  openPenaltyModal(item: any): void {
    this.selectedOverdueItem = item;
    this.penaltyReason = `Mượn thiết bị ${item.equipmentName || ''} quá hạn ${item.overdueDays || 1} ngày chưa trả`;
    this.penaltyDays = 14;
    this.cdr.detectChanges();
  }

  submitPenalty(): void {
    if (!this.selectedOverdueItem) return;
    if (!this.penaltyReason || !this.penaltyReason.trim()) {
      this.toast.showError('Vui lòng nhập lý do đánh phạt!');
      return;
    }

    this.isSubmittingPenalty = true;
    this.cdr.detectChanges();

    const penaltyData = {
      userId: this.selectedOverdueItem.borrowerId || this.selectedOverdueItem.userId || 5,
      borrowRequestId: this.selectedOverdueItem.requestId,
      penaltyReason: this.penaltyReason.trim(),
      penaltyDays: this.penaltyDays > 0 ? this.penaltyDays : 14
    };

    this.returnService.createPenalty(penaltyData).subscribe({
      next: () => {
        this.isSubmittingPenalty = false;
        this.toast.showSuccess(`Đã áp dụng án phạt vi phạm cho đơn mượn #${this.selectedOverdueItem.requestId} thành công!`);
        this.selectedOverdueItem = null;
        this.loadStaffStats();
      },
      error: (err) => {
        this.isSubmittingPenalty = false;
        this.toast.showError('Đánh phạt thất bại: ' + (err.error?.message || err.message));
        this.cdr.detectChanges();
      }
    });
  }
}
