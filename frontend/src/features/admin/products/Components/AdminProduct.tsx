import { useState } from "react";
import { Button, Input, Table, Alert, Drawer, Popconfirm } from "antd";
import type { TableColumnsType, TableProps } from "antd";
import {
  SearchOutlined,
  PlusOutlined,
  EditOutlined,
  DeleteOutlined,
} from "@ant-design/icons";

import { useProducts } from "@/hooks/products/useProducts";
import type { Product } from "@/features/products/types/product.types";
import { formatCurrency } from "@/utils/formatCurrency";
import useCreateProduct from "../hook/useCreateProduct";
import ProductForm from "./ProductForm";
import { useUpdateProduct } from "../hook/useUpdateProduct";
import useDeleteProduct from "../hook/useDeleteProduct";
import { useCategory } from "@/hooks/products/useCategory";

const AdminProduct = () => {
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const [isFormOpen, setIsFormOpen] = useState(false);
  const [selectedProduct, setSelectedProduct] = useState<Product | null>(null);
  const [filters, setFilters] = useState<{
    mainCategories: string[];
    categories: string[];
  }>({
    mainCategories: [],
    categories: [],
  });

  const [sorter, setSorter] = useState<{
    sortBy?: "price" | "rating" | "title";
    sortOrder?: "asc" | "desc";
  }>({});
  const updateProductMutation = useUpdateProduct();
  const createProductMutation = useCreateProduct();
  const deleteProductMutation = useDeleteProduct();
  const { data: categoryData } = useCategory();
  const pageSize = 10;
  const { data, isPending, isError, refetch } = useProducts(page, pageSize, {
    search,
    ...filters,
    ...sorter,
  });
  const products = data?.products ?? [];
  const handleTableChange: TableProps<Product>["onChange"] = (
    pagination,
    tableFilters,
    tableSorter,
  ) => {
    setPage(pagination.current ?? 1);

    setFilters({
      mainCategories: (tableFilters.mainCategory as string[]) ?? [],
      categories: (tableFilters.subCategory as string[]) ?? [],
    });

    const currentSorter = Array.isArray(tableSorter)
      ? tableSorter[0]
      : tableSorter;

    setSorter({
      sortBy: currentSorter.order
        ? (currentSorter.field as "price" | "rating" | "title")
        : undefined,

      sortOrder:
        currentSorter.order === "ascend"
          ? "asc"
          : currentSorter.order === "descend"
            ? "desc"
            : undefined,
    });
  };
  const selectedCategories = categoryData?.filter((category) =>
    filters.mainCategories.includes(category.mainCategory),
  );

  const subCategoryOptions = (
    selectedCategories?.length ? selectedCategories : (categoryData ?? [])
  )
    .flatMap((category) => category.subCategory)
    .filter((value, index, array) => array.indexOf(value) === index)
    .map((category) => ({
      text: category,
      value: category,
    }));
  const columns: TableColumnsType<Product> = [
    {
      title: "Product",
      key: "product",
      filters: subCategoryOptions,
      filteredValue: filters.categories,
      filterMultiple: true,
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
      filters: (categoryData ?? []).map((category) => ({
        text: category.mainCategory,
        value: category.mainCategory,
      })),
      filteredValue: filters.mainCategories,
      filterMultiple: true,
    },
    {
      title: "Price",
      dataIndex: "price",
      key: "price",
      sorter: true,
      sortOrder:
        sorter.sortBy === "price"
          ? sorter.sortOrder === "asc"
            ? "ascend"
            : "descend"
          : null,
      render: (price: number | null) => formatCurrency(price),
    },
    {
      title: "Rating",
      dataIndex: "rating",
      key: "rating",
      sorter: true,
      sortOrder:
        sorter.sortBy === "rating"
          ? sorter.sortOrder === "asc"
            ? "ascend"
            : "descend"
          : null,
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
            description="This product will be moved to deleted records."
            onConfirm={() => deleteProductMutation.mutate(product.id)}
            okText="Delete"
            cancelText="Cancel"
          >
            <Button
              danger
              icon={<DeleteOutlined />}
              loading={deleteProductMutation.isPending}
            />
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
            onChange={handleTableChange}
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
