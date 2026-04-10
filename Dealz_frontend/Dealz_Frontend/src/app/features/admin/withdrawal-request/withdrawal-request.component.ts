import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { SellerBankInfoVm } from '../seller-bank-info/model/seller-bank-info.model';
import { SellerBankInfoService } from '../seller-bank-info/seller-bank-info.service';
import { SellerWalletVm } from '../seller-wallet/model/sellerwallet.model';
import { SellerWalletService } from '../seller-wallet/service/seller-wallet.service';
import { InputWithdrawalRequestVm, WithdrawalRequestVm } from './model/withdrawal-request.model';
import { WithdrawalRequestService } from './service/withdrawal-request.service';

@Component({
  selector: 'app-withdrawal-request',
  imports: [CommonModule],
  templateUrl: './withdrawal-request.component.html',
  styleUrl: './withdrawal-request.component.css'
})
export class WithdrawalRequestComponent {
  withdrawalRequests: WithdrawalRequestVm[] = [];
  error: string = '';
  message: string = '';
  bankInfo!: SellerBankInfoVm | null;
  
  constructor(
    private withdrawalService: WithdrawalRequestService,
    private sellerBankInfoService: SellerBankInfoService,
    private walletService: SellerWalletService
  ) { }

  ngOnInit(): void {
    this.loadRequests();
  }

  loadBankInfo(sellerId: any): void {
    this.sellerBankInfoService.getBySellerIdAdmin(sellerId).subscribe({
      next: (data) => {
        this.bankInfo = data;
      },
      error: () => {
        this.error = 'Không thể tải thông tin ngân hàng';
      }
    });
  }
  loadRequests(): void {
    this.withdrawalService.getAll().subscribe({
      next: (data) => {
        const pendingRequests = data.filter(r => r.status === 'Pending');
        this.withdrawalRequests = pendingRequests;

        // Gọi API lấy bank info cho từng request
        this.withdrawalRequests.forEach((req, index) => {
          this.sellerBankInfoService.getBySellerIdAdmin(req.sellerId).subscribe({
            next: (bankInfo) => {
              this.withdrawalRequests[index].bankInfo = bankInfo;
            },
            error: () => {
              this.withdrawalRequests[index].bankInfo = null;
            }
          });
        });
      },
      error: () => {
        this.error = 'Không thể tải danh sách yêu cầu.';
      }
    });
  }

  processRequest(request: WithdrawalRequestVm, approve: boolean): void {
    this.error = '';
    this.message = '';

    const updatedRequest: InputWithdrawalRequestVm = {
      ...request,
      status: approve ? 'Approved' : 'Rejected',
      processedAt: new Date()
    };

    this.withdrawalService.update(request.withdrawalRequestId, updatedRequest).subscribe({
      next: () => {
        if (approve) {
          this.updateWalletAfterApproval(request.sellerId, request.amount);
        } else {
          this.revertPendingToBalance(request.sellerId, request.amount);
        }

        this.message = `Yêu cầu #${request.withdrawalRequestId} đã được ${approve ? 'duyệt' : 'từ chối'}.`;
        this.loadRequests();
      },
      error: () => {
        this.error = `Không thể xử lý yêu cầu #${request.withdrawalRequestId}`;
      }
    });
  }
  // Nếu admin duyệt: giảm pendingAmount
  updateWalletAfterApproval(sellerId: number, amount: number): void {
    this.walletService.getBySellerIdAdmin(sellerId).subscribe({
      next: (wallet: SellerWalletVm) => {
        if (wallet.sellerId !== sellerId) return;

        const updatedWallet: SellerWalletVm = {
          ...wallet,
          pendingAmount: wallet.pendingAmount - amount,
          lastUpdated: new Date()
        };

        this.walletService.update(wallet.sellerWalletId, updatedWallet).subscribe({
          next: () => {
            // success
          },
          error: () => {
            this.error = 'Lỗi khi cập nhật ví sau khi duyệt.';
          }
        });
      },
      error: () => {
        this.error = 'Không thể lấy ví để cập nhật.';
      }
    });
  }
  revertPendingToBalance(sellerId: number, amount: number): void {
    this.walletService.getBySellerIdAdmin(sellerId).subscribe({
      next: (wallet) => {
        const updatedWallet = {
          ...wallet,
          balance: wallet.balance + amount,
          pendingAmount: wallet.pendingAmount - amount,
          lastUpdated: new Date()
        };

        this.walletService.update(wallet.sellerWalletId, updatedWallet).subscribe({
          next: () => {
            // success
          },
          error: () => {
            this.error = 'Lỗi khi hoàn tiền vào ví sau khi từ chối.';
          }
        });
      },
      error: () => {
        this.error = 'Không thể lấy ví người bán để hoàn tiền.';
      }
    });
  }
}
