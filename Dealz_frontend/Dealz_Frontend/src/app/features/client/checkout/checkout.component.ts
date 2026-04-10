import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastService } from '../../../core/services/toast-service/toast.service';
import { CheckoutService } from './service/checkout.service';

@Component({
  selector: 'app-checkout',
  imports: [FormsModule, CommonModule],
  templateUrl: './checkout.component.html',
  styleUrl: './checkout.component.css'
})
export class CheckoutComponent {
  cartItems: any[] = [];
  discountAmount: number = 0;
  totalAmount: number = 0;

  formData: any;
  constructor(private router: Router, private checkoutService: CheckoutService, private toastService: ToastService) {
    this.formData = {
      firstName: '',
      lastName: '',
      phone: '',
      address: '',
      postcode: ''
    };
  }
  ngOnInit(): void {
    
    // Lấy dữ liệu từ sessionStorage
    const storedData = sessionStorage.getItem('checkoutData');
    if (storedData) {
      const { cartItems, discountAmount, totalAmount } = JSON.parse(storedData);
      this.cartItems = cartItems || [];
      this.discountAmount = discountAmount || 0;
      this.totalAmount = totalAmount || 0;
    }
  }
  onSubmit(): void {
    // Dữ liệu từ form
    const checkoutData = {
      cartItems: this.cartItems.map((item: any) => ({
        productId: item.productId,
        quantity: item.quantity,
        price: item.price,
        color: item.color
      })),
      discountAmount: this.discountAmount,
      totalAmount: this.totalAmount,
      orderInfo: this.formData
    };
    const data = JSON.stringify(checkoutData);
    const dataSend = JSON.parse(data);

    this.checkoutService.createOrder(this.formData).subscribe(
      (res) => {
        if (res.success) {
          localStorage.setItem('orderIds', JSON.stringify(res.orderIds));
          window.location.href = res.paymentUrl;
        } else {
          this.toastService.showError(res.message);
        }

      },
      (err) => {
        console.error(err);
      }
    )
  }
  onCodSubmit() {
    const checkoutData = {
      cartItems: this.cartItems.map((item: any) => ({
        productId: item.productId,
        quantity: item.quantity,
        price: item.price,
        color: item.color
      })),
      discountAmount: this.discountAmount,
      totalAmount: this.totalAmount,
      orderInfo: this.formData
    };
    const data = JSON.stringify(checkoutData);
    const dataSend = JSON.parse(data);

    this.checkoutService.createOrder(this.formData).subscribe(
      (res) => {
        if (res.success) {
          this.router.navigate(['/success']);
        } else {
          this.toastService.showError(res.message);
        }

      },
      (err) => {
        console.error(err);
      }
    )
  }
}
