import { ChangeDetectorRef, Component } from '@angular/core';
import { UserService } from './services/user.service';
import { CommonModule } from '@angular/common';
import { UserAddComponent } from './user-add/user-add.component';
import { UserEditComponent } from './user-edit/user-edit.component';
import { ToastService } from '../../../core/services/toast-service/toast.service';

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule, UserAddComponent, UserEditComponent],
  templateUrl: './user-management.component.html',
  styleUrls: ['./user-management.component.css']
})
export class UserManagementComponent {
  isUserModalOpen = false;
  currentPage = 1;
  totalPages = 1;
  pageSize = 10;
  totalCount = 0;
  users: any[] = [];
  searchKey = '';
  selectedUserIds: number[] = [];
  allSelected = false;

  // Modal xác nhận
  isModalOpen = false;
  selectedUser: any = null;
  action: 'block' | 'unblock' | 'delete' = 'block';

  constructor(
    private userService: UserService,
    private toastService: ToastService
  ) { }

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.userService.getUsers(this.currentPage, this.pageSize, this.searchKey).subscribe(
      (data: any) => {
        console.log('Dữ liệu trả về:', data);
        this.users = data.items || [];
        this.totalCount = data.totalCount;
        this.totalPages = Math.ceil(this.totalCount / this.pageSize);
      },
      (error) => {
        console.error('Error loading users:', error);
      }
    );
  }

  onPageSizeChange(event: Event): void {
    const target = event.target as HTMLSelectElement;
    this.pageSize = parseInt(target.value, 10);
    this.currentPage = 1;
    this.loadUsers();
  }

  onSearchKeyChange(event: Event): void {
    const target = event.target as HTMLInputElement;
    this.searchKey = target.value;
    this.currentPage = 1;
    this.loadUsers();
  }

  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
      this.loadUsers();
    }
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
      this.loadUsers();
    }
  }

  selectAll(event: Event): void {
    this.allSelected = (event.target as HTMLInputElement).checked;
    this.selectedUserIds = this.allSelected ? this.users.map(user => user.userId) : [];
  }

  isChecked(userId: number): boolean {
    return this.selectedUserIds.includes(userId);
  }

  toggleSelection(userId: number, event: Event): void {
    event.stopPropagation();
    const checked = (event.target as HTMLInputElement).checked;
    if (checked) {
      this.selectedUserIds.push(userId);
    } else {
      const index = this.selectedUserIds.indexOf(userId);
      if (index !== -1) this.selectedUserIds.splice(index, 1);
    }
    this.allSelected = this.selectedUserIds.length === this.users.length;
  }

  openModal(user: any, action: 'block' | 'unblock' | 'delete', event: Event): void {
    event.stopPropagation();
    if (action === 'delete' && this.selectedUserIds.length === 0) {
      this.toastService.showError('Vui lòng chọn ít nhất một user');
      return;
    }
    this.selectedUser = user;
    this.action = action;
    this.isModalOpen = true;
  }

  closeModal(): void {
    this.isModalOpen = false;
    this.selectedUser = null;
  }

  deleteSelectedUsers(): void {
    this.userService.deleteUsersByIdList(this.selectedUserIds).subscribe(
      () => {
        this.toastService.showSuccess('Xóa thành công!');
        this.loadUsers();
        this.selectedUserIds = [];
        this.allSelected = false;
      },
      (error) => console.error(error)
    );
  }

  openUserModal(user: any = null, event: MouseEvent): void {
    if ((event.target as HTMLElement).tagName !== 'INPUT') {
      this.selectedUser = user ? { ...user } : null;
      this.isUserModalOpen = true;
    }
  }

  closeUserModal(): void {
    this.isUserModalOpen = false;
    this.selectedUser = null;
  }

  confirmAction(): void {
    if (this.action === 'delete') {
      this.deleteSelectedUsers();
    }
    this.closeModal();
  }
}
