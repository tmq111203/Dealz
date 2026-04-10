import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputSellerBankInfoVm, SellerBankInfoVm } from './model/seller-bank-info.model';
import { SellerBankInfoService } from './seller-bank-info.service';

@Component({
  selector: 'app-seller-bank-info',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './seller-bank-info.component.html',
  styleUrl: './seller-bank-info.component.css'
})
export class SellerBankInfoComponent {
  bankInfoForm!: FormGroup;
  bankInfo!: SellerBankInfoVm | null;
  loading = false;
  successMessage = '';
  errorMessage = '';

  constructor(
    private sellerBankInfoService: SellerBankInfoService,
    private fb: FormBuilder
  ) { }

  ngOnInit(): void {
    this.initForm();
    this.loadBankInfo();
  }

  initForm(): void {
    this.bankInfoForm = this.fb.group({
      bankName: ['', Validators.required],
      accountNumber: ['', Validators.required],
      accountHolder: ['', Validators.required]
    });
  }

  loadBankInfo(): void {
    this.loading = true;
    this.sellerBankInfoService.getBySellerId().subscribe({
      next: (data) => {
        this.bankInfo = data;
        this.bankInfoForm.patchValue({
          bankName: data.bankName,
          accountNumber: data.accountNumber,
          accountHolder: data.accountHolder
        });
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Không thể tải thông tin ngân hàng';
        this.loading = false;
      }
    });
  }

  onSubmit(): void {
    if (!this.bankInfo || this.bankInfoForm.invalid) return;

    const updatedInfo: InputSellerBankInfoVm = {
      sellerId: this.bankInfo.sellerId,
      bankName: this.bankInfoForm.value.bankName,
      accountNumber: this.bankInfoForm.value.accountNumber,
      accountHolder: this.bankInfoForm.value.accountHolder,
      createdAt: this.bankInfo.createdAt  
    };
    this.sellerBankInfoService.update(this.bankInfo.sellerBankId, updatedInfo).subscribe({
      next: () => {
        this.successMessage = 'Cập nhật thông tin ngân hàng thành công!';
        this.errorMessage = '';
      },
      error: () => {
        this.errorMessage = 'Cập nhật thất bại';
        this.successMessage = '';
      }
    });
  }
}
