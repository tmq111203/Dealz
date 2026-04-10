import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { ProductService } from '../services/product.service';
import { ToastService } from '../../../../core/services/toast-service/toast.service';
import { CartService } from '../../cart/service/cart.service';

@Component({
  selector: 'app-product-list',
  imports: [CommonModule, RouterModule],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.css'
})
export class ProductListComponent implements OnInit {

  products: any[] = [];
  categories: string[] = ['Furniture', 'Decors', 'Kitchen', 'Wall', 'Electronics'];
  priceRanges = [
    { label: 'Dưới 2 triệu', value: 'under2m' },
    { label: '2 - 5 triệu', value: '2to5m' },
    { label: '5 - 10 triệu', value: '5to10m' },
    { label: '10 - 15 triệu', value: '10to15m' },
    { label: 'Trên 15 triệu', value: 'above15m' }
  ];
  filterRequest: any = {
    Search: '',
    category: [],
    prices: [],
    sort: '',
    pageNumber: 1,
    pageSize: 15
  };

  totalPages: number = 1; // Tổng số trang

  constructor(private productService: ProductService, private toastService: ToastService, private route: ActivatedRoute, private cartService: CartService) { }
  ngOnInit() {
    this.route.queryParams.subscribe((params) => {
      if (params['search']) {
        this.filterRequest.search = params['search'];
      }
      this.getFilteredProducts();
    });

  }
  getFilteredProducts() {
    console.log('filterRequest:', this.filterRequest);
    this.productService.filterProducts(this.filterRequest).subscribe(
      (data) => {
        console.log('Data:', data);
        console.log('Product:', data.products);
        console.log('totalspage:', data.totalPages);
        // Kiểm tra dữ liệu trả về
        if (data && Array.isArray(data.products)) {
          this.products = data.products;
          this.totalPages = data.totalPages;  // đảm bảo totalPages có giá trị mặc định
          this.calculatePagination(); // Tính toán danh sách phân trang
        } else {
          console.error('Dữ liệu trả về không có trường Products hoặc không phải mảng.');
        }
      },
      (error) => {
        console.error('Lỗi khi lấy danh sách sản phẩm:', error);
      }
    );
  }
  onCategoryFilterChange(event: any) {
    const category = event.target.value;
    if (event.target.checked) {
      this.filterRequest.category.push(category);
    } else {
      this.filterRequest.category = this.filterRequest.category.filter((b: string) => b !== category);
    }
    this.getFilteredProducts();
  }
  onPriceFilterChange(event: any) {
    const price = event.target.value;
    if (event.target.checked) {
      this.filterRequest.prices.push(price);
    } else {
      this.filterRequest.prices = this.filterRequest.prices.filter((p: string) => p !== price);
    }
    this.getFilteredProducts();
  }
  onSortChange(event: any) {
    this.filterRequest.sort = event.target.value;
    this.getFilteredProducts();
  }
  changePage(pageNumber: number) {
    if (pageNumber < 1 || pageNumber > this.totalPages) return; // Kiểm tra số trang hợp lệ
    this.filterRequest.pageNumber = pageNumber;
    this.getFilteredProducts();
  }
  pagination: any[] = [];

  calculatePagination() {
    const current = this.filterRequest.pageNumber;
    const total = this.totalPages;
    const delta = 2; // Số trang hiển thị xung quanh trang hiện tại
    const range = [];
    const rangeWithDots: any[] = [];
    let l: number;

    // Xác định khoảng hiển thị
    for (let i = Math.max(2, current - delta); i <= Math.min(total - 1, current + delta); i++) {
      range.push(i);
    }

    // Thêm các trang đầu, cuối và dấu "..."
    if (current - delta > 2) {
      rangeWithDots.push(1, '...');
    } else {
      rangeWithDots.push(1);
    }

    range.forEach((i) => {
      rangeWithDots.push(i);
    });

    if (current + delta < total - 1) {
      rangeWithDots.push('...', total);
    } else if (total > 1) {
      rangeWithDots.push(total);
    }

    this.pagination = rangeWithDots;
  }
  addToCart(productId: number) {
    this.cartService.updateCart(productId, 1).subscribe(
      (res) => {
        if (res.success) {
          this.toastService.showSuccess(res.message);
          this.cartService.fetchCartCount();
        } else {
          this.toastService.showError(res.message);
        }
      },
      (err) => {
        console.log(err);

      }
    )
  }
}
