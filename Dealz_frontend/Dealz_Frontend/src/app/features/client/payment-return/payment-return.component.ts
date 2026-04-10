import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { BASE_URL_API } from '../../../app.config';

@Component({
  selector: 'app-payment-return',
  imports: [],
  templateUrl: './payment-return.component.html',
  styleUrl: './payment-return.component.css'
})
export class PaymentReturnComponent {

  constructor(
    private route: ActivatedRoute,
    private http: HttpClient,
    private router: Router
  ) { }
  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      const responseCode = params['vnp_ResponseCode'];
      const transactionStatus = params['vnp_TransactionStatus'];

      if (responseCode === '00' && transactionStatus === '00') {
        // ✅ Thanh toán thành công
        const amount = +params['vnp_Amount'] / 100; // chia 100 vì VNPay trả x100
        const txnRef = params['vnp_TxnRef']; // ID giao dịch, bạn có thể dùng để map với đơn hàng

        // 📝 Giả sử frontend đã lưu danh sách orderIds trong localStorage trước đó
        const orderIds = JSON.parse(localStorage.getItem('orderIds') || '[]');

        const body = {
          orderIds: orderIds,
          amount: amount,
          fullName: 'Khách hàng', // có thể lấy từ user login nếu cần
          description: 'Thanh toán đơn hàng',
          createdDate: new Date().toISOString()
        };
        console.log(body);
        this.http.post(`${BASE_URL_API}/Payments/webhook`, body).subscribe({
          next: () => {
            alert('Thanh toán thành công!');
            localStorage.removeItem('orderIds'); // xoá sau khi gửi
            this.router.navigate(['/success']);
          },
          error: err => {
            console.error('Gửi webhook thất bại:', err);
            alert('Đã thanh toán nhưng xử lý đơn hàng thất bại.');
            this.router.navigate(['/']);
          }
        });
      } else {
        alert('Thanh toán thất bại hoặc bị huỷ.');
        this.router.navigate(['/']);
      }
    });
  }
}
