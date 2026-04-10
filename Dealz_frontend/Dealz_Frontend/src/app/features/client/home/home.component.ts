import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProductService } from '../product/services/product.service';
import { Product } from '../product/models/product.model';
import { RouterLink, RouterModule } from '@angular/router';
import { ToastService } from '../../../core/services/toast-service/toast.service';
import { CartService } from '../cart/service/cart.service';
@Component({
  selector: 'app-home',
  imports: [CommonModule, RouterModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  newestProducts: Product[] = [];
  recommendProducts: Product[] = [];

  constructor(private productService: ProductService, private toastService: ToastService, private cartService: CartService) { }
  ngOnInit(): void {
    this.loadNewestProducts();
    this.loadRecommendProducts();
  }

  loadNewestProducts(): void {
    this.productService.newestProducts().subscribe(
      (products) => {
        this.newestProducts = products;
      },
      (error) => {
        console.error('Error loading newest products:', error);
      }
    );
  }
  loadRecommendProducts(): void {
    this.productService.getRecommendedProducts().subscribe(
      (products) => {
        this.recommendProducts = products.slice(0, 4);
      },
      (error) => {
        console.error('Error loading newest products:', error);
      }
    );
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
  categories = [
    { name: 'Sản phậm Nội thất', slug: 'electronics', image: 'pngparadise.jpg' },
    { name: 'Sản phẩm Decor', slug: 'books', image: 'decor.png' },
    { name: 'Đồ làm bếp', slug: 'fashions', image: 'kitchenware.png' },
    { name: 'Đồ sơn tường', slug: 'toys', image: 'wallpaint.png' },
    { name: 'Đồ điện tử', slug: 'sports', image: 'electronics.png' },
  ];
}
