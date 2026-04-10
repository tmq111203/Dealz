import { Component, OnInit } from '@angular/core';
import { OrderService } from './service/order.service';
import { finalize } from 'rxjs/operators';
import { UserService } from '../user-management/services/user.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-order-management',
  imports: [CommonModule, FormsModule],
  templateUrl: './order-management.component.html',
  styleUrl: './order-management.component.css'
})
export class OrderManagementComponent implements OnInit {
  orders: any[] = [];
  selectedOrder: any | null = null;
  isSeller = false;
  userId = 0;
  loading = false;
  error = '';
  CurrUser = {
    userId: 0,
    email: '',
    role: ''
  };
  statuses = ['Pending', 'Confirmed by Seller', 'Delivering', 'completed'];
  editingOrderId: number | null = null;
  selectedStatus: string = '';

  constructor(private orderService: OrderService, private userService: UserService) { }
  ngOnInit(): void {
    this.userService.getCurrentUser().subscribe(
      (res) => {
        this.CurrUser.userId = res.data.userId;
        this.CurrUser.email = res.data.email;
        this.CurrUser.role = res.data.role;

        this.userId = this.CurrUser.userId;
        this.isSeller = this.CurrUser.role === 'seller';
        this.loadOrders();
      },
      (error) => {
        console.log("errorrrr!");
      }
    );
  }

  loadOrders() {
    this.loading = true;
    const observable = this.isSeller
      ? this.orderService.getOrdersBySeller(this.userId)
      : this.orderService.getOrdersByUser(this.userId);

    observable.pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: (res) => this.orders = res,
        error: (err) => this.error = 'Không thể tải danh sách đơn hàng.'
      });
  }

  viewDetails(order: any) {
    this.selectedOrder = order;
  }

  confirmOrder(orderId: number) {
    this.orderService.confirmOrderBySeller(orderId, this.userId).subscribe(() => this.loadOrders());
  }

  cancelOrder(orderId: number) {
    const cancel$ = this.isSeller
      ? this.orderService.cancelOrderBySeller(orderId, this.userId)
      : this.orderService.cancelOrderByCustomer(orderId, this.userId);

    cancel$.subscribe(() => this.loadOrders());
  }
  enableEditStatus(order: any) {
    this.editingOrderId = order.orderID;
    this.selectedStatus = order.status;
  }

  updateStatus(orderId: number) {
    if (!this.selectedStatus) return;
    this.orderService.updateOrderStatusBySeller(orderId, this.selectedStatus, this.userId)
      .subscribe(() => {
        this.editingOrderId = null;
        this.loadOrders();
      });
  }
}
