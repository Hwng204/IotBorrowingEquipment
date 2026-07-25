import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ClassService, ClassDto, CreateClassDto } from '../../../core/services/class.service';
import { UserService } from '../../../core/services/user';
import { ToastService } from '../../../core/services/toast';

@Component({
  selector: 'app-class-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './class-management.html',
  styleUrls: []
})
export class ClassManagementComponent implements OnInit {
  allClasses: ClassDto[] = [];
  classes: ClassDto[] = [];
  teachers: any[] = [];
  allStudents: any[] = [];
  availableStudents: any[] = [];

  searchTerm = '';
  isLoading = true;

  // Selected Class detail modal
  selectedClass: ClassDto | null = null;
  studentToAddId: number = 0;
  isAddingStudent = false;

  // Create / Edit Class modal
  showClassModal = false;
  editingClassId: number | null = null;
  classForm: CreateClassDto = {
    classCode: '',
    className: '',
    teacherId: 0
  };
  isSavingClass = false;

  constructor(
    private classService: ClassService,
    private userService: UserService,
    private toast: ToastService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadClasses();
    this.loadTeachers();
    this.loadStudents();
  }

  loadClasses(): void {
    this.isLoading = true;
    this.cdr.detectChanges();

    this.classService.getAll().subscribe({
      next: (data) => {
        this.allClasses = data || [];
        this.applyFilter();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi khi tải danh sách lớp học:', err);
        this.allClasses = [];
        this.classes = [];
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadTeachers(): void {
    this.userService.getUsers(1, 1000, '', 'Teacher').subscribe({
      next: (res) => {
        this.teachers = res.items || res.data || res || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Lỗi khi tải danh sách giảng viên:', err)
    });
  }

  loadStudents(): void {
    this.userService.getUsers(1, 1000, '', 'User').subscribe({
      next: (res) => {
        this.allStudents = res.items || res.data || res || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Lỗi khi tải danh sách sinh viên:', err)
    });
  }

  onSearch(): void {
    this.applyFilter();
  }

  applyFilter(): void {
    if (!this.searchTerm || !this.searchTerm.trim()) {
      this.classes = [...this.allClasses];
    } else {
      const kw = this.searchTerm.trim().toLowerCase();
      this.classes = this.allClasses.filter(c =>
        c.classCode.toLowerCase().includes(kw) ||
        c.className.toLowerCase().includes(kw) ||
        c.teacherName.toLowerCase().includes(kw)
      );
    }
    this.cdr.detectChanges();
  }

  openCreateModal(): void {
    this.editingClassId = null;
    this.classForm = { classCode: '', className: '', teacherId: 0 };
    this.showClassModal = true;
    this.cdr.detectChanges();
  }

  openEditModal(c: ClassDto): void {
    this.editingClassId = c.id;
    this.classForm = {
      classCode: c.classCode,
      className: c.className,
      teacherId: c.teacherId
    };
    this.showClassModal = true;
    this.cdr.detectChanges();
  }

  saveClass(): void {
    if (!this.classForm.classCode || !this.classForm.className || !this.classForm.teacherId) {
      this.toast.showError('Vui lòng điền đầy đủ thông tin mã lớp, tên lớp và giảng viên!');
      return;
    }

    this.isSavingClass = true;
    this.cdr.detectChanges();

    if (this.editingClassId) {
      this.classService.update(this.editingClassId, this.classForm).subscribe({
        next: () => {
          this.isSavingClass = false;
          this.showClassModal = false;
          this.toast.showSuccess('Cập nhật thông tin lớp học thành công!');
          this.loadClasses();
        },
        error: (err) => {
          this.isSavingClass = false;
          this.toast.showError(err.error?.message || 'Cập nhật lớp học thất bại!');
          this.cdr.detectChanges();
        }
      });
    } else {
      this.classService.create(this.classForm).subscribe({
        next: () => {
          this.isSavingClass = false;
          this.showClassModal = false;
          this.toast.showSuccess('Tạo lớp học mới thành công!');
          this.loadClasses();
        },
        error: (err) => {
          this.isSavingClass = false;
          this.toast.showError(err.error?.message || 'Tạo lớp học thất bại!');
          this.cdr.detectChanges();
        }
      });
    }
  }

  confirmDeleteClass(c: ClassDto): void {
    if (confirm(`Bạn có chắc chắn muốn xóa lớp học '${c.className}' (${c.classCode}) không?`)) {
      this.classService.delete(c.id).subscribe({
        next: () => {
          this.toast.showSuccess(`Đã xóa lớp học '${c.className}'!`);
          this.loadClasses();
        },
        error: (err) => {
          this.toast.showError(err.error?.message || 'Xóa lớp học thất bại!');
        }
      });
    }
  }

  openClassDetail(c: ClassDto): void {
    this.selectedClass = c;
    this.studentToAddId = 0;
    this.filterAvailableStudents();
    this.cdr.detectChanges();
  }

  filterAvailableStudents(): void {
    if (!this.selectedClass) return;
    const existingStudentIds = new Set((this.selectedClass.students || []).map(s => s.id));
    this.availableStudents = this.allStudents.filter(st => !existingStudentIds.has(st.id));
  }

  addStudentToClass(): void {
    if (!this.selectedClass || !this.studentToAddId) return;

    this.isAddingStudent = true;
    this.cdr.detectChanges();

    this.classService.addStudent(this.selectedClass.id, Number(this.studentToAddId)).subscribe({
      next: () => {
        this.isAddingStudent = false;
        this.toast.showSuccess('Đã thêm sinh viên vào lớp thành công!');
        
        // Reload class details
        this.classService.getById(this.selectedClass!.id).subscribe((updatedClass) => {
          this.selectedClass = updatedClass;
          this.studentToAddId = 0;
          this.filterAvailableStudents();
          this.loadClasses();
          this.cdr.detectChanges();
        });
      },
      error: (err) => {
        this.isAddingStudent = false;
        this.toast.showError(err.error?.message || 'Thêm sinh viên vào lớp thất bại!');
        this.cdr.detectChanges();
      }
    });
  }

  removeStudentFromClass(st: any): void {
    if (!this.selectedClass) return;

    if (confirm(`Bạn có chắc chắn muốn xóa sinh viên ${st.fullName} (${st.codeIdentify}) ra khỏi lớp này?`)) {
      this.classService.removeStudent(this.selectedClass.id, st.id).subscribe({
        next: () => {
          this.toast.showSuccess(`Đã xóa sinh viên ${st.fullName} khỏi lớp!`);
          
          this.classService.getById(this.selectedClass!.id).subscribe((updatedClass) => {
            this.selectedClass = updatedClass;
            this.filterAvailableStudents();
            this.loadClasses();
            this.cdr.detectChanges();
          });
        },
        error: (err) => {
          this.toast.showError(err.error?.message || 'Xóa sinh viên khỏi lớp thất bại!');
        }
      });
    }
  }
}
