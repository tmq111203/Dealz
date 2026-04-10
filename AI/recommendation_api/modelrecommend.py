from surprise import accuracy
import pandas as pd
from surprise import Dataset, Reader, SVD
from surprise.model_selection import train_test_split
import pickle

# Bước 1: Đọc dữ liệu
df = pd.read_csv("purchase_history.csv")

product_ids = df['ProductID'].unique().tolist()
with open("product_ids.pkl", "wb") as f:
    pickle.dump(product_ids, f)
    
# Bước 2: Cấu hình Reader với thang điểm rating (ví dụ: 1 đến 5)
reader = Reader(rating_scale=(1, 5))
data = Dataset.load_from_df(df[['UserID', 'ProductID', 'Rating']], reader)

# Bước 3: Chia tập train/test
trainset, testset = train_test_split(data, test_size=0.2)

# Bước 4: Huấn luyện mô hình với SVD (Collaborative Filtering)
model = SVD()
model.fit(trainset)

# Bước 5: Đánh giá (tùy chọn)
predictions = model.test(testset)
rmse = accuracy.rmse(predictions)
print(f"RMSE: {rmse:.4f}")

# Bước 6: Lưu mô hình để sử dụng sau này
with open("recommendation_model.pkl", "wb") as f:
    pickle.dump(model, f)

print("Mô hình đã được huấn luyện và lưu tại 'recommendation_model.pkl'")
