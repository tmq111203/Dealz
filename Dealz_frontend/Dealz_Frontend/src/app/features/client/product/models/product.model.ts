

export interface InputProduct {
    name: string;
    description: string;
    price: number;
    stock: number;
    image: string;
    categoryID: number;
    sellerID: number;
    createdAt: Date;
}

export interface Product extends InputProduct {
    productID: number;
}