import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserService } from '../../../core/services/user';
import { finalize, Subject, takeUntil } from 'rxjs';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner';

@Component({
  selector: 'app-admin-user-management',
  standalone: true,
  imports: [CommonModule, FormsModule, LoadingSpinnerComponent],
  templateUrl: './admin-user-management.html',
  styleUrls: ['./admin-user-management.css']
})
export class AdminUserManagement implements OnInit, OnDestroy {
  users: any[] = [];
  totalCount = 0;
  pageNumber = 1;
  pageSize = 10;
  searchKeyword = '';
  selectedRoleFilter = '';
  isLoading = true;
  private destroy$ = new Subject<void>();

  // Modal Sửa User
  showEditModal = false;
  editingUser: any = null;
  editForm = {
    fullName: '',
    email: '',
    codeIdentify: '',
    role: 'User',
    status: 'Active',
    newPassword: ''
  };
  isSaving = false;
  alertMessage: { type: string; text: string } | null = null;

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
    this.cdr.detectChanges();

    this.userService.getUsers(this.pageNumber, this.pageSize, this.searchKeyword, this.selectedRoleFilter)
      .pipe(
        takeUntil(this.destroy$),
        finalize(() => {
          this.isLoading = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (response) => {
          if (response && response.items) {
            this.users = response.items;
            this.totalCount = response.totalCount;
          } else if (response && response.Items) {
            this.users = response.Items;
            this.totalCount = response.TotalCount;
          } else if (Array.isArray(response)) {
            this.users = response;
            this.totalCount = response.length;
          } else {
            this.users = [];
            this.totalCount = 0;
          }
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Lỗi khi tải danh sách người dùng:', err);
          this.users = [];
          this.totalCount = 0;
          this.cdr.detectChanges();
        }
      });
  }

  onSearch(): void {
    this.pageNumber = 1;
    this.loadUsers();
  }

  get totalPages(): number {
    return Math.ceil(this.totalCount / this.pageSize) || 1;
  }

  get visiblePages(): (number | string)[] {
    const total = this.totalPages;
    const current = this.pageNumber;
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

  onPageChange(page: number | string): void {
    if (typeof page === 'number' && page >= 1 && page <= this.totalPages) {
      this.pageNumber = page;
      this.loadUsers();
    }
  }

  openEditModal(user: any): void {
    this.editingUser = user;
    this.editForm = {
      fullName: user.fullName || '',
      email: user.email || '',
      codeIdentify: user.codeIdentify || '',
      role: user.role || 'User',
      status: user.status || 'Active',
      newPassword: ''
    };
    this.alertMessage = null;
    this.showEditModal = true;
  }

  closeEditModal(): void {
    this.showEditModal = false;
    this.editingUser = null;
    this.alertMessage = null;
  }

  onSaveUser(): void {
    if (!this.editingUser) return;
    this.isSaving = true;
    this.alertMessage = null;

    const payload = {
      fullName: this.editForm.fullName,
      newPassword: this.editForm.newPassword ? this.editForm.newPassword : null
    };

    this.userService.updateUser(this.editingUser.id, payload).subscribe({
      next: (res) => {
        this.isSaving = false;
        this.closeEditModal();
        this.loadUsers();
      },
      error: (err) => {
        this.isSaving = false;
        const msg = err.error?.message || err.error?.title || 'Cập nhật thất bại. Vui lòng kiểm tra lại!';
        this.alertMessage = { type: 'danger', text: msg };
        this.cdr.detectChanges();
      }
    });
  }
}
