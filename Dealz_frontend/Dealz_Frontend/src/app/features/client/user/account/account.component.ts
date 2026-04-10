import { Component } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { UserService } from '../../../admin/user-management/services/user.service';
import { ToastService } from '../../../../core/services/toast-service/toast.service';
import { CommonModule } from '@angular/common';
import { ValidatorsService } from '../../../../core/services/validators-service/validators.service';
import { AuthService } from '../../../auth/services/auth.service';
import { log } from '@angular-devkit/build-angular/src/builders/ssr-dev-server';
import { Router } from '@angular/router';
import { UserClientService } from '../service/user-client.service';
import { OrderService } from '../../../admin/order-management/service/order.service';
@Component({
  selector: 'app-account',
  imports: [FormsModule, CommonModule],
  templateUrl: './account.component.html',
  styleUrl: './account.component.css'
})
export class AccountComponent {
  user = {
    userId: 0,
    email: '',
  };
  orders: any[] = []
  passwordModel = {
    currentPassword: '',
    password: '',
    re_password: '',
  };
  isDetailView = false;
  selectedOrder: any = null;
  orderDetails: any[] = []; // Thêm biến để lưu chi tiết đơn hàng

  private modelChangePassword: any;

  currentTab: string = 'account-info';

  constructor(
    private router: Router,
    private orderAdminService: OrderService,
    private userService: UserClientService,
    private toastService: ToastService,
    private validateService: ValidatorsService
  ) { }
  ngOnInit(): void {
    this.userService.getCurrentUser().subscribe(
      (res) => {
        this.user.userId = res.data.userId;
        this.user.email = res.data.email;

        // Gọi sau khi userId đã có
        this.orderAdminService.getOrdersByUser(this.user.userId).subscribe(
          {
            next: (data) => this.orders = data,
            error: (err) => console.error('Lỗi tải đơn hàng:', err)
          });
      },
      (error) => {
        this.router.navigateByUrl('/login');
      }
    );
  }

  // order tab
  viewOrderDetails(order: any) {
    this.selectedOrder = order;
    this.isDetailView = true;
    console.log(this.selectedOrder);
  }
  goBack() {
    this.isDetailView = false;
    this.selectedOrder = null;
  }
  transform(status: string): string {
    switch (status) {
      case 'Pending':
        return 'Chờ xác nhận';
      case 'Confirmed by Seller':
        return 'Đã xác nhận đơn hàng';
      case 'Delivering':
        return 'Đang vận chuyển';
      case 'completed':
        return 'Đã vận chuyển';
      case 'Cancelled by Customer':
        return 'Đơn hàng đã bị từ chối';
      default:
        return 'Không xác định';
    }
  }
  cancelOrder(orderId: number): void {
    if (confirm('Bạn có chắc chắn muốn hủy đơn hàng này không?')) {
      // Gửi yêu cầu đến API để hủy đơn hàng
      this.orderAdminService.cancelOrderByCustomer(orderId, this.user.userId).subscribe(
        (response) => {
          this.goBack();
          if (response.success) {
            this.toastService.showSuccess(response.message);
          } else {
            this.toastService.showError(response.message);
          }
        },
        (error) => {
          console.error('Lỗi khi hủy đơn hàng:', error);
          this.toastService.showError('Có lỗi xảy ra khi hủy đơn hàng. Vui lòng thử lại.');
        }
      );
    }
  }

  switchTab(tab: string) {
    this.currentTab = tab;
  }

  // chage password tab
  onChangePassword(form: NgForm) {
    this.validateService.matchPasswords(form);
    // Gửi dữ liệu tới server hoặc xử lý logic khác
    if (!form.invalid) {
      this.modelChangePassword = {
        currentPassword: this.passwordModel.currentPassword,
        newPassword: this.passwordModel.password,
        confirmPassword: this.passwordModel.re_password
      }
      this.userService.changePassword(this.modelChangePassword).subscribe(
        (res) => {
          if (res.success) {
            this.toastService.showSuccess(res.message);
          } else {
            this.toastService.showError(res.message);
          }
        },
        (err) => {
          console.error('Đổi mật khẩu thất bại:', err);
          if (!err.error.success) {
            this.toastService.showError(err.error.message);
          }
          else {
            this.toastService.showError('Lỗi gửi yêu cầu');
          }
        }
      );
    }
  }
}
