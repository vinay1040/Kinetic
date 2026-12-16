import { useState } from "react";
import { Button, Input, Table, Alert, Drawer, Popconfirm } from "antd";
import type { TableColumnsType } from "antd";
import { SearchOutlined, PlusOutlined, EditOutlined, DeleteOutlined } from "@ant-design/icons";

import { useProducts } from "@/hooks/products/useProducts";
import type { Product } from "@/features/products/types/product.types";
import { formatCurrency } from "@/utils/formatCurrency";
import useCreateProduct from "../hook/useCreateProduct";
import ProductForm from "./ProductForm";
import { useUpdateProduct } from "../hook/useUpdateProduct";
import useDeleteProduct from "../hook/useDeleteProduct";

const AdminProduct = () => {
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const [isFormOpen, setIsFormOpen] = useState(false);
  const [selectedProduct, setSelectedProduct] = useState<Product | null>(null);

  const updateProductMutation = useUpdateProduct();
  const createProductMutation = useCreateProduct();
  const deleteProductMutation = useDeleteProduct();
  const pageSize = 10;

  const { data, isPending, isError, refetch } = useProducts(page, pageSize, {
    search,
  });

  const products = data?.products ?? [];

  const columns: TableColumnsType<Product> = [
    {
      title: "Product",
      key: "product",
      render: (_, product) => (
        <div className="flex items-center gap-3">
          <img
            src={product.thumbnail}
            alt={product.title}
            className="h-12 w-12 rounded-lg border border-slate-200 object-contain"
          />
          <div className="min-w-0">
            <p className="max-w-xs truncate font-medium text-slate-800">
              {product.title}
            </p>
            <p className="text-xs text-slate-500">{product.subCategory}</p>
          </div>
        </div>
      ),
    },
    {
      title: "Category",
      dataIndex: "mainCategory",
      key: "mainCategory",
    },
    {
      title: "Price",
      dataIndex: "price",
      key: "price",
      render: (price: number | null) => formatCurrency(price),
    },
    {
      title: "Rating",
      dataIndex: "rating",
      key: "rating",
      render: (rating: number | null) =>
        rating !== null ? rating.toFixed(1) : "—",
    },
    {
      title: "Actions",
      key: "actions",
      render: (_, product) => (
        <div className="space-x-2">
          <Button
            type="default"
            icon={<EditOutlined />}
            onClick={() => {
              setSelectedProduct(product);
              setIsFormOpen(true);
            }}
          >
            Edit
          </Button>
          <Popconfirm
            title="Delete this product?"
            description="This action cannot be undone."
            onConfirm={() => deleteProductMutation.mutate(product.id)}
            okText="Delete"
            cancelText="Cancel"
          >
            <Button
              danger
              icon={<DeleteOutlined />}
              loading={deleteProductMutation.isPending}
            >
            </Button>
          </Popconfirm>
        </div>
      ),
    },
  ];

  return (
    <div className="space-y-6">
      <div className="flex justify-between">
        <Input
          allowClear
          prefix={<SearchOutlined className="text-slate-400" />}
          placeholder="Search products..."
          value={search}
          onChange={(event) => {
            setSearch(event.target.value);
            setPage(1);
          }}
          className="max-w-md"
        />
        <Button
          type="primary"
          icon={<PlusOutlined />}
          onClick={() => {
            setSelectedProduct(null);
            setIsFormOpen(true);
          }}
        >
          Add Product
        </Button>
      </div>

      {isError ? (
        <Alert
          type="error"
          showIcon
          title="Unable to load products"
          description="Please try again."
          action={
            <Button size="small" onClick={() => refetch()}>
              Retry
            </Button>
          }
        />
      ) : (
        <div className="rounded-lg border border-slate-200 bg-white">
          <Table<Product>
            rowKey="id"
            columns={columns}
            dataSource={products}
            loading={isPending}
            scroll={{ x: true, y: 400 }}
            pagination={{
              current: page,
              pageSize,
              total: data?.totalProducts ?? 0,
              showSizeChanger: false,
              onChange: (nextPage) => setPage(nextPage),
              showTotal: (total) => `Total ${total} products`,
            }}
          />
        </div>
      )}
      <Drawer
        title={selectedProduct ? "Edit Product" : "Add New Product"}
        placement="right"
        width="min(650px, 100vw)"
        open={isFormOpen}
        onClose={() => {
          setIsFormOpen(false);
          setSelectedProduct(null);
        }}
        destroyOnHidden
      >
        <ProductForm
          initialValues={selectedProduct ?? undefined}
          loading={
            createProductMutation.isPending || updateProductMutation.isPending
          }
          onCancel={() => {
            setIsFormOpen(false);
            setSelectedProduct(null);
          }}
          onSubmit={(values) => {
            if (selectedProduct) {
              updateProductMutation.mutate(
                {
                  id: selectedProduct.id,
                  updateData: values,
                },
                {
                  onSuccess: () => {
                    setIsFormOpen(false);
                    setSelectedProduct(null);
                  },
                },
              );
            } else {
              createProductMutation.mutate(values, {
                onSuccess: () => setIsFormOpen(false),
              });
            }
          }}
        />
      </Drawer>
    </div>
  );
};

export default AdminProduct;
