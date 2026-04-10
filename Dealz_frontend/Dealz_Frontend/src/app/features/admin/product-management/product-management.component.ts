import { Component, OnInit } from '@angular/core';
import { ProductVm, InputProductVm } from './models/product.model';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProductService } from './services/product.service';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { CategoryService } from '../category-management/service/category.service';
import { CategoryVm } from '../category-management/models/category.model';
import { UserClientService } from '../../client/user/service/user-client.service';

@Component({
  selector: 'app-product-management',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './product-management.component.html',
  styleUrl: './product-management.component.css'
})
export class ProductManagementComponent implements OnInit {
  products: ProductVm[] = [];
  productForm!: FormGroup;
  isEditMode = false;
  currentEditingId: number | null = null;
  categories: CategoryVm[] = [];
  user = {
    userId: 0,
    email: '',
  };

  constructor(private productService: ProductService, private categoryService: CategoryService, private userService: UserClientService, private fb: FormBuilder) { }

  ngOnInit(): void {
    this.loadProducts();
    this.initForm();
    this.loadCategories();
    this.userService.getCurrentUser().subscribe(
      (res) => {
        this.user.userId = res.data.userId;
        this.user.email = res.data.email;
      },
      (error) => {
        console.log("Errow while get user data!");
      }
    );
  }

  initForm(): void {
    this.productForm = this.fb.group({
      name: ['', Validators.required],
      description: [''],
      price: [0, [Validators.required, Validators.min(0)]],
      stock: [0, [Validators.required, Validators.min(0)]],
      image: [''],
      categoryName: ['', Validators.required], // để binding với <select>
      categoryID: [0], // gửi qua API
      sellerID: [this.user.userId, Validators.required],
      createdAt: [new Date().toISOString().slice(0, 10)]
    });
  }
  loadCategories(): void {
    this.categoryService.getAllCategories().subscribe(data => {
      this.categories = data;
    });
  }
  loadProducts(): void {
    this.productService.getAllProductsBySeller().subscribe(data => {
      this.products = data;
    });
  }

  openAddModal(): void {
    this.isEditMode = false;
    this.currentEditingId = null;
    this.productForm.reset({
      name: '',
      description: '',
      price: 0,
      stock: 0,
      image: '',
      categoryID: 0,
      sellerID: this.user.userId,
      createdAt: new Date().toISOString().slice(0, 10)
    });
    (document.getElementById('productModal') as any).showModal();
  }
  // Khi người dùng chọn tên danh mục => tìm ID và patch lại categoryID
  onCategoryChange(name: string): void {
    const selected = this.categories.find(c => c.name === name);
    if (selected) {
      this.productForm.patchValue({ categoryID: selected.categoryID });
    }
  }
  openEditModal(product: ProductVm): void {
    this.isEditMode = true;
    this.currentEditingId = product.productID;

    const category = this.categories.find(c => c.categoryID === product.categoryID);

    this.productForm.patchValue({
      ...product,
      categoryName: category?.name || ''
    });

    (document.getElementById('productModal') as any).showModal();
  }

  closeModal(): void {
    (document.getElementById('productModal') as any).close();
  }

  saveProduct(): void {
    const productData: InputProductVm = this.productForm.value;

    if (this.isEditMode && this.currentEditingId !== null) {
      this.productService.updateProduct(this.currentEditingId, productData).subscribe(() => {
        this.loadProducts();
        this.closeModal();
      });
    } else {
      this.productService.addNewProduct(productData).subscribe(() => {
        this.loadProducts();
        this.closeModal();
      });
    }
  }

  deleteProduct(id: number): void {
    if (confirm('Bạn có chắc chắn muốn xóa sản phẩm này?')) {
      this.productService.deleteProduct(id).subscribe(() => {
        this.loadProducts();
      });
    }
  }
}
