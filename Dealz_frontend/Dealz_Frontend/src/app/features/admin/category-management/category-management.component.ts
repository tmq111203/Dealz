import { Component, OnInit } from '@angular/core';
import { CategoryService } from './service/category.service';
import { CategoryVm, InputCategoryVm } from './models/category.model';
import { FormBuilder, FormGroup, Validators } from '@angular/forms'
import { ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
@Component({
  selector: 'app-category-management',
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './category-management.component.html',
  styleUrl: './category-management.component.css'
})
export class CategoryManagementComponent {
  categories: CategoryVm[] = [];
  form: FormGroup;
  isEditMode = false;
  selectedCategoryId: number | null = null;
  loading = false;
  errorMessage = '';

  constructor(
    private categoryService: CategoryService,
    private fb: FormBuilder
  ) {
    this.form = this.fb.group({
      name: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.getCategories();
  }

  getCategories(): void {
    this.loading = false;
    this.categoryService.getAllCategories().subscribe({
      next: (data) => {
        this.categories = data;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Failed to load categories.';
        this.loading = false;
      }
    });
  }

  submit(): void {
    const input: InputCategoryVm = { name: this.form.value.name };

    if (this.isEditMode && this.selectedCategoryId !== null) {
      this.categoryService.updateCategory(this.selectedCategoryId, input).subscribe(() => {
        this.resetForm();
        this.getCategories();
      });
    } else {
      this.categoryService.addCategory(input).subscribe(() => {
        this.resetForm();
        this.getCategories();
      });
    }
  }

  editCategory(category: CategoryVm): void {
    this.isEditMode = true;
    this.selectedCategoryId = category.categoryID;
    this.form.patchValue({ name: category.name });
  }

  deleteCategory(id: number): void {
    if (confirm('Are you sure you want to delete this category?')) {
      this.categoryService.deleteCategory(id).subscribe(() => {
        this.getCategories();
      });
    }
  }

  resetForm(): void {
    this.form.reset();
    this.isEditMode = false;
    this.selectedCategoryId = null;
  }
}
