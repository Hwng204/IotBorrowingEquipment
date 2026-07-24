import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { BorrowRequestService } from '../../../core/services/borrow-request';
import { ToastService } from '../../../core/services/toast';

@Component({
  selector: 'app-borrow-history',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container mt-4 mb-5">
      <div class="d-flex justify-content-between align-items-center mb-4 border-bottom pb-3">
        <div>
          <h2 class="fw-bold text-dark mb-1">Lịch Sử Mượn Trả Thiết Bị Cá Nhân</h2>
          <p class="text-muted small mb-0">Theo dõi toàn bộ trạng thái các phiếu mượn thiết bị IoT bạn đã đăng ký</p>
        </div>
      </div>

      <!-- Bộ Lọc & Tìm Kiếm -->
      <div class="card border rounded-3 bg-white shadow-sm mb-4">
        <div class="card-body p-3">
          <div class="row g-3">
            <div class="col-md-7">
              <input type="text" class="form-control" 
                placeholder="Tìm theo Mã đơn, Tên thiết bị, Mã AssetCode..." 
                [(ngModel)]="searchTerm" 
                (input)="onFilterChange()">
            </div>
            <div class="col-md-3">
              <select class="form-select" [(ngModel)]="selectedStatus" (change)="onFilterChange()">
                <option value="">-- Tất cả trạng thái --</option>
                <option value="Pending">Pending (Chờ duyệt)</option>
                <option value="Approved">Approved (Đang mượn)</option>
                <option value="Overdue">Overdue (Quá hạn)</option>
                <option value="Completed">Completed (Đã trả)</option>
                <option value="Rejected">Rejected (Từ chối)</option>
                <option value="Cancelled">Cancelled (Đã hủy)</option>
              </select>
            </div>
            <div class="col-md-2">
              <button class="btn btn-dark w-100 fw-semibold" (click)="onFilterChange()">
                Lọc Đơn
              </button>
            </div>
          </div>
        </div>
      </div>

      <div *ngIf="isLoading" class="text-center py-5">
        <div class="spinner-border text-secondary" role="status"></div>
        <div class="text-muted mt-2 small">Đang tải lịch sử mượn trả...</div>
      </div>

      <!-- Bảng Danh Sách Lịch Sử Mượn Trả -->
      <div class="card border rounded-3 bg-white shadow-sm" *ngIf="!isLoading">
        <div class="table-responsive rounded-3">
          <table class="table table-hover align-middle mb-0">
            <thead class="table-light text-uppercase fs-7">
              <tr>
                <th style="width: 8%">Mã Đơn</th>
                <th style="width: 15%">Ngày Đăng Ký</th>
                <th style="width: 15%">Hạn Trả Dự Kiến</th>
                <th style="width: 15%">Ngày Trả Thực Tế</th>
                <th style="width: 15%">Trạng Thái</th>
                <th style="width: 22%">Thiết Bị Mượn</th>
                <th style="width: 10%" class="text-center">Thao Tác</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let req of pagedRequests">
                <td><strong class="text-dark font-monospace">#{{ req.id }}</strong></td>
                <td class="text-muted small">{{ req.requestDate | date:'dd/MM/yyyy HH:mm' }}</td>
                <td class="fw-semibold text-dark small">{{ req.planReturnDate | date:'dd/MM/yyyy' }}</td>
                <td class="small">
                  <span *ngIf="req.actualReturnDate" class="text-success fw-semibold">{{ req.actualReturnDate | date:'dd/MM/yyyy HH:mm' }}</span>
                  <span *ngIf="!req.actualReturnDate" class="text-muted">Chưa hoàn trả</span>
                </td>
                <td>
                  <span class="badge px-3 py-1 font-monospace fs-7" [ngClass]="{
                    'bg-secondary text-white': req.status === 'Pending',
                    'bg-dark text-white': req.status === 'Approved',
                    'bg-success text-white': req.status === 'Completed',
                    'bg-danger text-white': req.status === 'Overdue' || req.status === 'Rejected',
                    'bg-light text-dark border': req.status === 'Cancelled'
                  }">
                    {{ req.status }}
                  </span>
                </td>
                <td>
                  <ul class="list-unstyled mb-0 small">
                    <li *ngFor="let d of req.details" class="mb-1">
                      <span class="fw-bold text-dark me-1">• {{ d.equipmentName }}</span>
                      <span class="font-monospace text-muted fs-8">({{ d.assetCode || 'Self-assigned' }})</span>
                    </li>
                  </ul>
                </td>
                <td class="text-center">
                  <button class="btn btn-sm btn-outline-danger px-3 fw-bold" 
                          *ngIf="req.status === 'Pending'" 
                          (click)="cancel(req.id)">
                    Hủy Đơn
                  </button>
                </td>
              </tr>
              <tr *ngIf="filteredRequests.length === 0">
                <td colspan="7" class="text-center py-5 text-muted">
                  Không tìm thấy đơn mượn nào phù hợp với bộ lọc.
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- Phân Trang (Pagination) -->
        <div class="card-footer bg-white border-top py-3 d-flex justify-content-between align-items-center" *ngIf="filteredRequests.length > 0">
          <span class="text-muted small">
            Hiển thị {{ getStartIndex() }} - {{ getEndIndex() }} trong tổng số <strong>{{ filteredRequests.length }}</strong> đơn mượn
          </span>

          <nav *ngIf="totalPages > 1">
            <ul class="pagination pagination-sm mb-0">
              <li class="page-item" [class.disabled]="pageNumber === 1">
                <button class="page-item link-secondary page-link" (click)="goToPage(pageNumber - 1)">Trang trước</button>
              </li>
              <li class="page-item" *ngFor="let page of getPagesArray()" [class.active]="page === pageNumber">
                <button class="page-link" [class.bg-dark]="page === pageNumber" [class.border-dark]="page === pageNumber" (click)="goToPage(page)">{{ page }}</button>
              </li>
              <li class="page-item" [class.disabled]="pageNumber === totalPages">
                <button class="page-link link-secondary" (click)="goToPage(pageNumber + 1)">Trang sau</button>
              </li>
            </ul>
          </nav>
        </div>
      </div>
    </div>
  `
})
export class BorrowHistoryComponent implements OnInit {
  allRequests: any[] = [];
  filteredRequests: any[] = [];
  pagedRequests: any[] = [];

  isLoading = true;
  searchTerm = '';
  selectedStatus = '';

  // Pagination Parameters
  pageNumber = 1;
  pageSize = 5;
  totalPages = 1;

  constructor(
    private borrowService: BorrowRequestService,
    private toast: ToastService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadHistory();
  }

  loadHistory(): void {
    this.isLoading = true;
    this.cdr.detectChanges();

    this.borrowService.getMyRequests().subscribe({
      next: (data) => {
        this.allRequests = data || [];
        this.applyFilterAndPaginate();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi tải lịch sử mượn trả:', err);
        this.allRequests = [];
        this.applyFilterAndPaginate();
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onFilterChange(): void {
    this.pageNumber = 1; // Reset về trang 1 khi lọc
    this.applyFilterAndPaginate();
  }

  applyFilterAndPaginate(): void {
    let result = [...this.allRequests];

    // Lọc theo trạng thái
    if (this.selectedStatus) {
      result = result.filter(r => r.status === this.selectedStatus);
    }

    // Lọc theo từ khóa tìm kiếm
    if (this.searchTerm && this.searchTerm.trim()) {
      const keyword = this.searchTerm.trim().toLowerCase();
      result = result.filter(r => {
        const idMatch = r.id.toString().includes(keyword);
        const statusMatch = r.status.toLowerCase().includes(keyword);
        const detailMatch = r.details && r.details.some((d: any) => 
          (d.equipmentName && d.equipmentName.toLowerCase().includes(keyword)) ||
          (d.assetCode && d.assetCode.toLowerCase().includes(keyword))
        );
        return idMatch || statusMatch || detailMatch;
      });
    }

    this.filteredRequests = result;
    this.totalPages = Math.ceil(this.filteredRequests.length / this.pageSize) || 1;
    if (this.pageNumber > this.totalPages) this.pageNumber = this.totalPages;

    // Phân trang slice array
    const startIdx = (this.pageNumber - 1) * this.pageSize;
    const endIdx = startIdx + this.pageSize;
    this.pagedRequests = this.filteredRequests.slice(startIdx, endIdx);
    this.cdr.detectChanges();
  }

  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages) return;
    this.pageNumber = page;
    this.applyFilterAndPaginate();
  }

  getPagesArray(): number[] {
    return Array.from({ length: this.totalPages }, (_, i) => i + 1);
  }

  getStartIndex(): number {
    return this.filteredRequests.length === 0 ? 0 : (this.pageNumber - 1) * this.pageSize + 1;
  }

  getEndIndex(): number {
    const end = this.pageNumber * this.pageSize;
    return end > this.filteredRequests.length ? this.filteredRequests.length : end;
  }

  cancel(id: number): void {
    if (confirm(`Bạn có chắc chắn muốn hủy đơn mượn #${id} này?`)) {
      this.borrowService.cancel(id).subscribe({
        next: () => {
          this.toast.showSuccess(`Đã hủy đơn mượn #${id} thành công!`);
          this.loadHistory();
        },
        error: (err) => {
          this.toast.showError('Hủy đơn mượn thất bại: ' + (err.error?.message || err.message));
        }
      });
    }
  }
}
