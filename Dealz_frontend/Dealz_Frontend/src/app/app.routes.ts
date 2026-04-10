import { Routes } from '@angular/router';
import { ClientLayoutComponent } from './features/client/client-layout/client-layout.component';
import { ProductListComponent } from './features/client/product/product-list/product-list.component';
import { HomeComponent } from './features/client/home/home.component';
import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';
import { VerifyEmailComponent } from './features/auth/verify-email/verify-email.component';
import { UserManagementComponent } from './features/admin/user-management/user-management.component';
import { AdminLayoutComponent } from './features/admin/admin-layout/admin-layout.component';
import { authGuard } from './features/auth/guards/auth.guard';
import { AccountComponent } from './features/client/user/account/account.component';
import { CategoryManagementComponent } from './features/admin/category-management/category-management.component';
import { ProductManagementComponent } from './features/admin/product-management/product-management.component';
import { CartComponent } from './features/client/cart/cart.component';
import { ProductDetailComponent } from './features/client/product-detail/product-detail.component';
import { AboutComponent } from './features/client/about/about.component';
import { BlogsComponent } from './features/client/blogs/blogs.component';
import { ContactComponent } from './features/client/contact/contact.component';
import { OrderManagementComponent } from './features/admin/order-management/order-management.component';
import { CheckoutComponent } from './features/client/checkout/checkout.component';
import { PaymentReturnComponent } from './features/client/payment-return/payment-return.component';
import { PaymentSuccessComponent } from './features/client/payment-success/payment-success.component';
import { SellerWalletComponent } from './features/admin/seller-wallet/seller-wallet.component';
import { WithdrawalRequestComponent } from './features/admin/withdrawal-request/withdrawal-request.component';
import { SellerBankInfoComponent } from './features/admin/seller-bank-info/seller-bank-info.component';
import { ForgotPasswordComponent } from './features/auth/forgot-password/forgot-password.component';
import { ResetPasswordComponent } from './features/auth/reset-password/reset-password.component';
import { PromotionComponent } from './features/admin/promotion/promotion.component';

export const routes: Routes = [
    {
        path: 'admin',
        component: AdminLayoutComponent,
        canActivate: [authGuard],
        data: { role: ['admin', 'seller'], title: 'Admin - MobliePhoneSale' },
        children: [
            { path: 'user-management', component: UserManagementComponent },
            { path: 'category-management', component: CategoryManagementComponent },
            { path: 'product-management', component: ProductManagementComponent },
            { path: 'order-management', component: OrderManagementComponent },
            { path: 'seller-wallet', component: SellerWalletComponent }, 
            { path: 'withdrawal-request', component: WithdrawalRequestComponent },
            { path: 'seller-bank-info', component: SellerBankInfoComponent },
            { path: 'promotion', component: PromotionComponent },
        ],
    },
    { path: '', redirectTo: '/home', pathMatch: 'full' },
    {
        path: '',
        component: ClientLayoutComponent,
        children: [
            { path: 'home', component: HomeComponent, data: { title: 'Trang chủ' } }, // Trang chủ của client
            { path: 'products', component: ProductListComponent, data: { title: 'Cửa hàng' } }, // Danh sách sản phẩm
            { path: 'about', component: AboutComponent, data: { title: 'Thông tin' } }, // Danh sách sản phẩm
            { path: 'blogs', component: BlogsComponent, data: { title: 'Bài viết' } }, // Danh sách sản phẩm
            { path: 'contact', component: ContactComponent, data: { title: 'Liên hệ, hỗ trợ' } }, // Danh sách sản phẩm
            { path: 'cart', component: CartComponent }, // Giỏ hàng
            { path: 'checkout', component: CheckoutComponent }, // Thanh toán
            { path: 'payment-return', component: PaymentReturnComponent }, // Thanh toán
            { path: 'success', component: PaymentSuccessComponent }, // Thanh toán
            {
                path: 'product/:id',
                component: ProductDetailComponent
            },

            // auth
            { path: 'login', component: LoginComponent, data: { title: 'Đăng nhập' } },
            { path: 'register', component: RegisterComponent, data: { title: 'Đăng ký' } },
            { path: 'forgot-password', component: ForgotPasswordComponent, data: { title: 'Quên mật khẩu' } },
            { path: 'reset-password', component: ResetPasswordComponent, data: { title: 'Khôi phục mật khẩu' } },
            // user
            { path: 'account', component: AccountComponent, data: { title: 'Tài khoản' } },
            { path: 'verify-email', component: VerifyEmailComponent },
        ]
    }
];
