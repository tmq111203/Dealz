import pandas as pd
import pyodbc
import pickle
from surprise import Dataset, Reader, SVD
from surprise.model_selection import train_test_split
from surprise import accuracy

# 1. Kết nối DB và đọc dữ liệu
conn_str = (
    'DRIVER={ODBC Driver 17 for SQL Server};'
    'SERVER=localhost;DATABASE=DealzDatabase;Trusted_Connection=yes;'
)
query = """
SELECT 
    o.UserID,
    od.ProductID,
    od.Quantity,
    o.OrderDate
FROM 
    Orders o
JOIN 
    OrderDetails od ON o.OrderID = od.OrderID
JOIN 
    Products p ON od.ProductID = p.ProductID
"""
new_df = pd.read_sql(query, pyodbc.connect(conn_str))
new_df = new_df.rename(columns={"Quantity": "Rating"})
new_df["Rating"] = new_df["Rating"].clip(upper=5).astype(float)

# 2. Đọc dữ liệu cũ (nếu có)
try:
    old_df = pd.read_csv("ai_recommend/purchase_history.csv")
except FileNotFoundError:
    old_df = pd.DataFrame(columns=["UserID", "ProductID", "Rating"])

# 3. Kết hợp và loại bỏ trùng lặp
combined_df = pd.concat([old_df, new_df[["UserID", "ProductID", "Rating"]]])
combined_df.drop_duplicates(inplace=True)

# 4. Lưu lại file CSV
combined_df.to_csv("ai_recommend/purchase_history.csv", index=False)
print("✅ Dữ liệu đã được cập nhật và lưu vào 'purchase_history.csv'.")

# 5. Huấn luyện mô hình mới
reader = Reader(rating_scale=(1, 5))
data = Dataset.load_from_df(
    combined_df[['UserID', 'ProductID', 'Rating']], reader)
trainset, testset = train_test_split(data, test_size=0.2)

model = SVD()
model.fit(trainset)

predictions = model.test(testset)
rmse = accuracy.rmse(predictions)
print(f"✅ Huấn luyện xong - RMSE: {rmse:.4f}")

# 6. Lưu model
with open("ai_recommend/recommendation_model.pkl", "wb") as f:
    pickle.dump(model, f)

# 7. Lưu danh sách sản phẩm
product_ids = combined_df['ProductID'].unique().tolist()
with open("ai_recommend/product_ids.pkl", "wb") as f:
    pickle.dump(product_ids, f)

print("✅ Model và danh sách sản phẩm đã được lưu.")
