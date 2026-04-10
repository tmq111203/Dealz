import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { InputWithdrawalRequestVm, WithdrawalRequestVm } from '../withdrawal-request/model/withdrawal-request.model';
import { WithdrawalRequestService } from '../withdrawal-request/service/withdrawal-request.service';
import { SellerWalletVm } from './model/sellerwallet.model';
import { SellerWalletService } from './service/seller-wallet.service';

@Component({
  selector: 'app-seller-wallet',
  imports: [CommonModule, FormsModule],
  templateUrl: './seller-wallet.component.html',
  styleUrl: './seller-wallet.component.css'
})
export class SellerWalletComponent implements OnInit {
  wallet: SellerWalletVm | null = null;
  withdrawalAmount: number = 0;
  message: string = '';
  error: string = '';

  constructor(
    private walletService: SellerWalletService,
    private withdrawalRequestService: WithdrawalRequestService
  ) { }

  ngOnInit(): void {
    this.loadWallet();
  }

  loadWallet(): void {
    this.walletService.getBySellerId().subscribe({
      next: (data) => {
        this.wallet = data;
        this.loadWithdrawalRequests(); // ✅ Gọi ở đây sau khi wallet đã có dữ liệu
      },
      error: () => {
        this.error = 'Không thể tải thông tin ví.';
      }
    });
  }

  requestWithdrawal(): void {
    this.message = '';
    this.error = '';

    if (!this.wallet) {
      this.error = 'Không có thông tin ví.';
      return;
    }

    if (this.withdrawalAmount <= 0) {
      this.error = 'Số tiền rút phải lớn hơn 0.';
      return;
    }

    if (this.withdrawalAmount < 50000) {
      this.error = 'Số tiền rút tối thiểu là 50,000 VND.';
      return;
    }

    if (this.withdrawalAmount > this.wallet.balance) {
      this.error = 'Số dư không đủ.';
      return;
    }

    const request: InputWithdrawalRequestVm = {
      withdrawalRequestId: 0,
      sellerId: this.wallet.sellerId,
      amount: this.withdrawalAmount,
      status: 'Pending',
      requestedAt: new Date(),
      processedAt: undefined
    };

    this.withdrawalRequestService.create(request).subscribe({
      next: () => {
        // ✅ Cập nhật số dư trong ví
        this.updateWalletPendingAmount(this.withdrawalAmount);

        this.message = 'Yêu cầu rút tiền đã được gửi.';
        this.withdrawalAmount = 0;
        this.loadWithdrawalRequests(); // reload danh sách yêu cầu
      },
      error: () => {
        this.error = 'Gửi yêu cầu rút tiền thất bại.';
      }
    });
  }

  updateWalletPendingAmount(amount: number): void {
    if (!this.wallet) return;

    const updatedWallet = {
      ...this.wallet,
      balance: this.wallet.balance - amount,
      pendingAmount: this.wallet.pendingAmount + amount,
      lastUpdated: new Date()
    };

    this.walletService.update(this.wallet.sellerWalletId, updatedWallet).subscribe({
      next: () => {
        this.wallet = updatedWallet;
      },
      error: () => {
        this.error = 'Lỗi khi cập nhật số dư ví.';
      }
    });
  }
  withdrawalRequests: WithdrawalRequestVm[] = [];

  loadWithdrawalRequests(): void {
    this.withdrawalRequestService.getAll().subscribe({
      next: (data) => {
        // Lọc theo sellerId của ví hiện tại
        this.withdrawalRequests = data.filter(req => req.sellerId === this.wallet?.sellerId);
      },
      error: () => {
        console.error('Không thể tải danh sách yêu cầu rút tiền');
      }
    });
  }
  
}
