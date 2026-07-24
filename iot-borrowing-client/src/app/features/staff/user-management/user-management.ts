import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserService } from '../../../core/services/user';
import { finalize, Subject, takeUntil } from 'rxjs';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner';

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule, FormsModule, LoadingSpinnerComponent],
  templateUrl: './user-management.html',
  styleUrls: ['./user-management.css']
})
export class UserManagement implements OnInit, OnDestroy {
  // Dữ liệu bảng danh sách người dùng
  users: any[] = [];
  totalCount = 0;
  pageNumber = 1;
  pageSize = 10;
  searchKeyword = '';
  selectedRoleFilter = '';
  isLoading = true;
  private destroy$ = new Subject<void>();

  // Quản lý Modal hiển thị Lịch sử của Staff
  selectedUser: any = null;
  showStaffModal = false;

  // Dữ liệu lịch sử tải về cho sinh viên được chọn
  borrowHistory: any[] = [];
  penaltyHistory: any[] = [];

  constructor(
    private userService: UserService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadUsers();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadUsers(): void {
    this.isLoading = true;
    this.cdr.detectChanges(); // Ép cập nhật UI ngay lập tức

    this.userService.getUsers(this.pageNumber, this.pageSize, this.searchKeyword, this.selectedRoleFilter)
      .pipe(
        takeUntil(this.destroy$),
        finalize(() => {
          this.isLoading = false;
          this.cdr.detectChanges(); // Ép cập nhật UI khi có dữ liệu (hoặc lỗi)
        })
      )
      .subscribe({
        next: (response) => {
          let rawList: any[] = [];
          if (response && response.items) {
            rawList = response.items;
          } else if (Array.isArray(response)) {
            rawList = response;
          } else {
            rawList = [];
          }

          // Staff chỉ được xem danh sách Sinh viên (User/Student) và Giảng viên (Teacher)
          this.users = rawList.filter(u => {
            const r = (u.role || '').toLowerCase();
            return r === 'user' || r === 'student' || r === 'teacher';
          });
          this.totalCount = this.users.length;
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Không kết nối được tới API người dùng:', err);
        }
      });
  }

  onSearch(): void {
    this.pageNumber = 1;
    this.loadUsers();
  }

  onPageChange(page: number): void {
    if (page < 1 || (this.pages.length > 0 && page > this.pages.length)) return;
    this.pageNumber = page;
    this.loadUsers();
  }

  get totalPages(): number {
    return Math.ceil(this.totalCount / this.pageSize);
  }

  get pages(): number[] {
    const total = this.totalPages;
    if (total <= 1) return [1];
    return Array.from({ length: total }, (_, i) => i + 1);
  }

  // Khi bấm xem chi tiết: Mở thẳng modal lịch sử & án phạt của Staff
  onViewDetail(user: any): void {
    this.selectedUser = user;
    this.loadStudentHistory(user.id);
    this.showStaffModal = true;
  }

  // Tải dữ liệu lịch sử mượn trả và vi phạm từ API
  loadStudentHistory(userId: number): void {
    this.borrowHistory = [];
    this.penaltyHistory = [];

    this.userService.getBorrowHistoryByUserId(userId).subscribe({
      next: (data) => this.borrowHistory = data,
      error: (err) => console.error('Error loading borrow history:', err)
    });

    this.userService.getPenaltiesByUserId(userId).subscribe({
      next: (data) => this.penaltyHistory = data,
      error: (err) => console.error('Error loading penalties:', err)
    });
  }

  closeModals(): void {
    this.showStaffModal = false;
    this.selectedUser = null;
  }
}