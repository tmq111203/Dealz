import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ProductService } from '../product/services/product.service';
import { Product } from '../product/models/product.model';
import { ReviewWithUser, InputProductReviewVm } from '../product/models/productReview.model';
import { CommonModule } from '@angular/common';
import { UserService } from '../../admin/user-management/services/user.service';
import { forkJoin, map } from 'rxjs';
import { FormsModule } from '@angular/forms';
@Component({
  selector: 'app-product-detail',
  imports: [CommonModule, FormsModule],
  templateUrl: './product-detail.component.html',
  styleUrl: './product-detail.component.css'
})
export class ProductDetailComponent implements OnInit {
  productId!: number;
  product: any;
  reviewsWithUser: ReviewWithUser[] = [];
  newReview: InputProductReviewVm = {
    productID: 0,
    userID: 0,
    rating: 5,
    comment: '',
    createdAt: new Date()
  };
  user = {
    userId: 0,
    email: '',
  };
  constructor(private route: ActivatedRoute, private productService: ProductService, private userService: UserService) { }

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      this.productId = +params['id'];
      this.loadProduct();
      this.loadReviewsWithUsers();
    });
    this.userService.getCurrentUser().subscribe(
      (res) => {
        this.user.userId = res.data.userId;
        this.user.email = res.data.email;
      },
      (error) => {
        // this.router.navigateByUrl('/login');
      }
    );
  }
  loadProduct() {
    this.productService.getProductById(this.productId).subscribe(data => {
      this.product = data;
    });
  }
  loadReviewsWithUsers() {
    this.productService.getReviewsByProductId(this.productId).subscribe(reviews => {
      const requests = reviews.map(review =>
        this.userService.getUserById(String(review.userID)).pipe(
          // Trả về object gộp giữa review và email
          map(user => ({ review, userEmail: user.email }))
        )
      );

      forkJoin(requests).subscribe((data: ReviewWithUser[]) => {
        this.reviewsWithUser = data;
      });
    });
  }
  submitReview() {
    if (!this.user) {
      alert("Vui lòng đăng nhập để đánh giá sản phẩm.");
      return;
    }

    this.newReview.productID = this.productId;
    this.newReview.userID = this.user.userId; // đã có từ Auth hoặc getCurrentUser
    this.newReview.createdAt = new Date();
    console.log('newReview', this.newReview);
    this.productService.addReview(this.newReview).subscribe({
      next: res => {
        alert("Đánh giá thành công!");
        this.loadReviewsWithUsers(); // reload comment list
        this.newReview.rating = 5;
        this.newReview.comment = '';
      },
      error: err => {
        console.error(err);
        alert("Lỗi khi gửi đánh giá.");
      }
    });
  }
}
