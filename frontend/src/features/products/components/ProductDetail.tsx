
import { useState } from "react";
import { Link, useNavigate, useParams } from "react-router";
import {
  ArrowLeft,
  Heart,
  Minus,
  Plus,
  ShoppingBag,
  Star,
  Truck,
  ShieldCheck,
  X,
} from "lucide-react";

import { useCartContext } from "@/features/cart/context/CartContext";
import { useWishlist } from "@/features/wishlist/context/WishlistContext";
import { formatCurrency } from "@/utils/formatCurrency";
import { useProductDetail } from "../../../hooks/products/useProductDetail";

const ProductDetail = () => {
  const { id } = useParams();
  const navigate = useNavigate();

  const { addToCart } = useCartContext();
  const { isWishlisted, toggleWishlist } = useWishlist();

  const [selectedImage, setSelectedImage] = useState("");
  const [quantity, setQuantity] = useState(1);

  const { data: product, isPending, isError, error } = useProductDetail(id);

  // Loading
  if (isPending) {
    return (
      <main className="min-h-screen px-4 py-10 sm:px-6">
        <div className="mx-auto grid max-w-7xl gap-8 lg:grid-cols-2">
          <div className="aspect-square animate-pulse rounded-3xl bg-slate-200" />
          <div className="space-y-5">
            <div className="h-5 w-28 animate-pulse rounded bg-slate-200" />
            <div className="h-10 w-3/4 animate-pulse rounded bg-slate-200" />
            <div className="h-14 w-48 animate-pulse rounded bg-slate-200" />
            <div className="h-12 w-full animate-pulse rounded bg-slate-200" />
          </div>
        </div>
      </main>
    );
  }

  // Error or product not found
  if (isError || !product) {
    return (
      <main className="flex min-h-[70vh] items-center justify-center px-4">
        <div className="text-center">
          <h1 className="text-2xl font-bold text-slate-900">
            {isError ? "Something went wrong" : "Product not found"}
          </h1>

          <p className="mt-3 text-sm text-slate-500">
            {error instanceof Error
              ? error.message
              : "We couldn't find this product."}
          </p>

          <Link
            to="/store"
            className="mt-6 inline-flex items-center gap-2 rounded-xl bg-primary px-5 py-3 text-sm font-semibold text-white"
          >
            <ArrowLeft size={17} />
            Back to Store
          </Link>
        </div>
      </main>
    );
  }

  // Product images
  const images = [
    ...new Set([product.thumbnail, ...(product.images ?? [])].filter(Boolean)),
  ];

  const activeImage = selectedImage || images[0] || "";

  // Product pricing
  const currentPrice = product.price;
  const originalPrice = product.originalPrice;

  const hasValidPrice = currentPrice !== null;
  const hasDiscount =
    currentPrice !== null &&
    originalPrice !== null &&
    originalPrice > currentPrice;

  const discountPercentage = hasDiscount
    ? Math.round(((originalPrice - currentPrice) / originalPrice) * 100)
    : 0;

  // Wishlist
  const saved = isWishlisted(product.id);

  // Add to cart
  const handleAddToCart = () => {
    if (!hasValidPrice) return;

    addToCart(product, quantity);
  };

  return (
    <main className="min-h-screen bg-slate-50/60 px-4 py-6 sm:px-4">
      <div className="mx-auto max-w-7xl">

        {/* Navigation */}
        <div className="mb-6 flex flex-wrap items-center gap-2 text-sm text-slate-500">
          <button
            type="button"
            onClick={() => navigate(-1)}
            className="flex items-center gap-2 hover:text-primary"
          >
            <ArrowLeft size={17} />
            Back
          </button>

          <span>/</span>

          <Link to="/store" className="hover:text-primary">
            Store
          </Link>

          <span>/</span>

          <span className="truncate capitalize text-slate-800">
            {product.category.replaceAll("-", " ")}
          </span>
        </div>

        {/* Main product layout */}
        <div className="grid gap-3 lg:grid-cols-2">

          {/* Image gallery */}
          <section className="flex min-w-0 gap-">

            {/* Thumbnails */}
            {images.length > 1 && (
              <div className="flex max-h-[500px] shrink-0 flex-col gap-3 overflow-y-auto">
                {images.map((image, index) => (
                  <button
                    key={image}
                    type="button"
                    onClick={() => setSelectedImage(image)}
                    aria-label={`View product image ${index + 1}`}
                    className={`h-16 w-16 shrink-0 overflow-hidden rounded-xl border-2 bg-white p-2 sm:h-20 sm:w-20 ${
                      activeImage === image
                        ? "border-primary"
                        : "border-slate-200"
                    }`}
                  >
                    <img
                      src={image}
                      alt={`${product.title} ${index + 1}`}
                      className="h-full w-full object-contain"
                    />
                  </button>
                ))}
              </div>
            )}

            {/* Main image */}
            <div className="relative flex aspect-square min-w-0 flex-1 items-center justify-center overflow-hidden rounded-3xl bg-white p-5 sm:p-10">

              {hasDiscount && (
                <span className="absolute left-5 top-5 rounded-lg bg-red-500 px-3 py-1.5 text-xs font-semibold text-white">
                  {discountPercentage}% OFF
                </span>
              )}

              <button
                type="button"
                onClick={() => toggleWishlist(product)}
                aria-label={saved ? "Remove from wishlist" : "Add to wishlist"}
                className="absolute right-5 top-5 flex h-11 w-11 items-center justify-center rounded-full bg-white shadow-sm hover:text-red-500"
              >
                <Heart
                  size={20}
                  className={saved ? "fill-red-500 text-red-500" : ""}
                />
              </button>

              {activeImage ? (
                <img
                  src={activeImage}
                  alt={product.title}
                  className="h-full w-full object-contain"
                />
              ) : (
                <p className="text-sm text-slate-400">
                  No product image available
                </p>
              )}
            </div>
          </section>

          {/* Product information */}
          <section className="rounded-3xl bg-white p-3 sm:p-4">

            {/* Category and rating */}
            <div className="flex flex-wrap items-center justify-between gap-3">
              {product.rating !== null ? (
                <div className="flex items-center gap-1.5">
                  <Star
                    size={17}
                    className="fill-amber-400 text-amber-400"
                  />

                  <span className="text-sm font-semibold">
                    {product.rating.toFixed(1)}
                  </span>

                  {product.numberOfRatings !== null && (
                    <span className="text-xs text-slate-400">
                      ({product.numberOfRatings.toLocaleString("en-IN")} ratings)
                    </span>
                  )}
                </div>
              ) : (
                <span className="text-xs text-slate-400">
                  Not rated yet
                </span>
              )}
            </div>

            {/* Title */}
            <h1 className="mt-5 text-2xl font-bold leading-tight text-slate-900 sm:text-2xl">
              {product.title}
            </h1>

            {/* Category hierarchy */}
            <div className="mt-3 flex flex-wrap items-center gap-2 text-sm text-slate-500">
              <span>{product.mainCategory}</span>
              <span>•</span>
              <span>{product.subCategory}</span>
            </div>

            {/* Pricing */}
            <div className="mt-8 border-y border-slate-100 py-6">
              <div className="flex flex-wrap items-center gap-3">
                <span className="text-3xl font-bold text-slate-900 sm:text-4xl">
                  {formatCurrency(currentPrice)}
                </span>

                {hasDiscount && (
                  <span className="text-base text-slate-400 line-through">
                    {formatCurrency(originalPrice)}
                  </span>
                )}
              </div>

              {hasDiscount && (
                <p className="mt-2 text-sm font-medium text-green-600">
                  You save {formatCurrency(originalPrice - currentPrice)} (
                  {discountPercentage}% off)
                </p>
              )}
            </div>

            {/* Quantity */}
            <div className="mt-7">
              <p className="mb-3 text-sm font-semibold text-slate-800">
                Quantity
              </p>

              <div className="flex w-fit items-center overflow-hidden rounded-xl border border-slate-200">
                <button
                  type="button"
                  aria-label="Decrease quantity"
                  disabled={quantity <= 1}
                  onClick={() =>
                    setQuantity((current) => Math.max(1, current - 1))
                  }
                  className="flex h-11 w-12 items-center justify-center hover:bg-slate-50 disabled:opacity-40"
                >
                  <Minus size={16} />
                </button>

                <span className="flex h-11 w-12 items-center justify-center border-x border-slate-200 text-sm font-semibold">
                  {quantity}
                </span>

                <button
                  type="button"
                  aria-label="Increase quantity"
                  disabled={quantity >= 100}
                  onClick={() =>
                    setQuantity((current) => Math.min(100, current + 1))
                  }
                  className="flex h-11 w-12 items-center justify-center hover:bg-slate-50 disabled:opacity-40"
                >
                  <Plus size={16} />
                </button>
              </div>
            </div>

            {/* Purchase buttons */}
            <div className="mt-8 flex flex-col gap-3 sm:flex-row">
              <button
                type="button"
                disabled={!hasValidPrice}
                onClick={handleAddToCart}
                className="flex h-12 flex-1 items-center justify-center gap-2 rounded-xl bg-primary px-5 text-sm font-semibold text-white hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-50"
              >
                <ShoppingBag size={19} />
                Add to Cart
              </button>

              <button
                type="button"
                onClick={() => toggleWishlist(product)}
                aria-label={saved ? "Remove from wishlist" : "Add to wishlist"}
                className={`flex h-12 items-center justify-center gap-2 rounded-xl border px-5 text-sm font-semibold ${
                  saved
                    ? "border-red-200 bg-red-50 text-red-500"
                    : "border-slate-200 text-slate-700 hover:border-slate-400"
                }`}
              >
                <Heart
                  size={19}
                  className={saved ? "fill-red-500" : ""}
                />
                <span className="sm:hidden">
                  {saved ? "Saved" : "Wishlist"}
                </span>
              </button>
            </div>

            {!hasValidPrice && (
              <p className="mt-3 text-xs text-red-500">
                This product currently has no available price.
              </p>
            )}

            {/* Store information */}
            <div className="mt-8 space-y-4 border-t border-slate-100 pt-6">
              <div className="flex items-center gap-3">
                <Truck size={20} className="text-slate-500" />
                <div>
                  <p className="text-sm font-semibold text-slate-800">
                    Delivery information
                  </p>
                  <p className="text-xs text-slate-500">
                    Delivery options and charges are shown at checkout.
                  </p>
                </div>
              </div>

              <div className="flex items-center gap-3">
                <ShieldCheck size={20} className="text-slate-500" />
                <div>
                  <p className="text-sm font-semibold text-slate-800">
                    Secure shopping
                  </p>
                  <p className="text-xs text-slate-500">
                    Your order is processed through Kinetic checkout.
                  </p>
                </div>
              </div>
            </div>
          </section>
        </div>

        {/* Product information */}
        <section className="mt-10 rounded-3xl bg-white p-5 sm:p-8">
          <h2 className="text-xl font-bold text-slate-900">
            Product Information
          </h2>

          <div className="mt-6 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
            {[
              {
                label: "Category",
                value: product.category.replaceAll("-", " "),
              },
              {
                label: "Main Category",
                value: product.mainCategory || "N/A",
              },
              {
                label: "Sub Category",
                value: product.subCategory || "N/A",
              },
              {
                label: "Customer Rating",
                value:
                  product.rating !== null
                    ? `${product.rating.toFixed(1)} / 5`
                    : "Not rated",
              },
            ].map((item) => (
              <div key={item.label} className="rounded-2xl bg-slate-50 p-5">
                <p className="text-xs font-medium uppercase text-slate-400">
                  {item.label}
                </p>

                <p className="mt-2 text-sm font-semibold capitalize text-slate-800">
                  {item.value}
                </p>
              </div>
            ))}
          </div>
        </section>
      </div>
    </main>
  );
};

export default ProductDetail;