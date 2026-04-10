import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputPromotionVm, PromotionVm } from './model/promotion.model';
import { PromotionService } from './service/promotion.service';

@Component({
  selector: 'app-promotion',
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './promotion.component.html',
  styleUrl: './promotion.component.css'
})
export class PromotionComponent {
  promotions: PromotionVm[] = [];
  selectedPromotion?: PromotionVm;
  promotionForm!: FormGroup;
  isEditMode = false;
  editId: number | null = null;
  errorMessage = '';

  constructor(
    private promotionService: PromotionService,
    private fb: FormBuilder
  ) { }

  ngOnInit(): void {
    this.loadPromotions();
    this.initForm();
  }

  // Khởi tạo form
  initForm(): void {
    this.promotionForm = this.fb.group({
      code: ['', Validators.required],
      discount: [0, [Validators.required, Validators.min(1)]],
      startDate: ['', Validators.required],
      endDate: ['', Validators.required],
      isActive: [true]
    });
  }

  // Lấy danh sách khuyến mãi
  loadPromotions(): void {
    this.promotionService.getAllPromotions().subscribe({
      next: data => this.promotions = data,
      error: err => this.errorMessage = 'Lỗi khi tải danh sách khuyến mãi.'
    });
  }

  // Chọn mã để xem chi tiết
  getPromotionById(id: number): void {
    this.promotionService.getPromotionById(id).subscribe({
      next: data => this.selectedPromotion = data,
      error: err => this.errorMessage = `Không tìm thấy mã khuyến mãi với ID ${id}.`
    });
  }

  // Gửi form thêm/sửa
  onSubmit(): void {
    if (this.promotionForm.invalid) return;

    const promotionData: InputPromotionVm = this.promotionForm.value;

    if (this.isEditMode && this.editId !== null) {
      // Cập nhật
      this.promotionService.updatePromotion(this.editId, promotionData).subscribe({
        next: () => {
          this.loadPromotions();
          this.cancelEdit();
        },
        error: err => this.errorMessage = 'Cập nhật thất bại.'
      });
    } else {
      // Thêm mới
      this.promotionService.addPromotion(promotionData).subscribe({
        next: () => {
          this.loadPromotions();
          this.promotionForm.reset({ isActive: true });
        },
        error: err => this.errorMessage = 'Thêm mã thất bại.'
      });
    }
  }

  // Xóa mã
  deletePromotion(id: number): void {
    if (confirm(`Bạn có chắc muốn xóa mã khuyến mãi ID ${id}?`)) {
      this.promotionService.deletePromotion(id).subscribe({
        next: () => this.loadPromotions(),
        error: err => this.errorMessage = 'Xoá thất bại.'
      });
    }
  }

  // Bắt đầu chế độ chỉnh sửa
  editPromotion(promotion: PromotionVm): void {
    this.isEditMode = true;
    this.editId = promotion.promoID;
    this.promotionForm.patchValue(promotion);
  }

  // Hủy chế độ chỉnh sửa
  cancelEdit(): void {
    this.isEditMode = false;
    this.editId = null;
    this.promotionForm.reset({ isActive: true });
  }
}
