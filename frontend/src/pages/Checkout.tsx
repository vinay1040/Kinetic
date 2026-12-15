
import { useEffect, useState } from "react";
import { Link, useNavigate } from "react-router";
import { message } from "antd";
import {
  ArrowLeft,
  MapPin,
  Package,
  ShieldCheck,
  ShoppingBag,
  Truck,
  Plus,
} from "lucide-react";

import { useAddress } from "@/features/addresses/hooks/useAddress";
import { useAddAddress } from "@/features/addresses/hooks/useAddAddress";
import { AddressCard } from "@/features/addresses/components/AddressCard";
import type { AddressRequest } from "@/features/addresses/types/address.types";

import { useCreateOrder } from "@/hooks/orders/useCreateOrder";
import { useCartContext } from "@/features/cart/context/CartContext";
import { formatCurrency } from "@/utils/formatCurrency";
import { Back } from "@/components/shared/Back";
import { AddressModal } from "@/features/addresses/components/AddressModel";

const Checkout = () => {
  const [selectedAddressId, setSelectedAddressId] = useState("");
  const [isAddressModalOpen, setIsAddressModalOpen] = useState(false);

  const navigate = useNavigate();

  const { cart, loading: cartLoading, error: cartError } =
    useCartContext();

  const {
    data: addresses = [],
    isPending: addressesLoading,
    isError: addressesError,
  } = useAddress();

  const addAddress = useAddAddress();
  const createOrder = useCreateOrder();

  // Select the default address, or the first address.
  useEffect(() => {
    if (selectedAddressId || addresses.length === 0) return;

    const defaultAddress = addresses.find(
      (address) => address.isDefault,
    );

    setSelectedAddressId(defaultAddress?.id ?? addresses[0].id);
  }, [addresses, selectedAddressId]);

  // Add a new address.
  const handleAddAddress = async (values: AddressRequest) => {
    const request: AddressRequest = {
      ...values,
      label: values.label.trim(),
      fullName: values.fullName.trim(),
      phone: values.phone.trim(),
      addressLine1: values.addressLine1.trim(),
      addressLine2: values.addressLine2.trim(),
      city: values.city.trim(),
      state: values.state.trim(),
      postalCode: values.postalCode.trim(),
      country: values.country.trim(),
    };

    try {
      const newAddress = await addAddress.mutateAsync(request);

      setSelectedAddressId(newAddress.id);
      setIsAddressModalOpen(false);

      message.success("Address added successfully.");
    } catch {
      message.error("Could not save the address. Please try again.");
    }
  };

  const hasUnavailablePrice = cart.some(
    (item) => item.product.price === null,
  );

  const subtotal = cart.reduce(
    (total, item) =>
      total + (item.product.price ?? 0) * item.quantity,
    0,
  );

  const shipping = 0;
  const total = subtotal + shipping;

  // Place order.
  const handlePlaceOrder = async () => {
    if (!selectedAddressId) {
      message.warning("Please select a shipping address.");
      return;
    }

    if (cart.length === 0) {
      message.warning("Your cart is empty.");
      return;
    }

    if (hasUnavailablePrice) {
      message.error(
        "Some products have unavailable prices. Please update your cart.",
      );
      return;
    }

    try {
      const response = await createOrder.mutateAsync({
        shippingAddressId: selectedAddressId,
      });

      message.success(response.message || "Order placed successfully.");

      navigate(`/profile/orders/${response.order.id}`);
    } catch {
      message.error(
        "Could not place your order. Please check your address, product prices and stock.",
      );
    }
  };

  // Loading
  if (cartLoading || addressesLoading) {
    return (
      <main className="mx-auto max-w-6xl px-4 py-12">
        <div className="animate-pulse space-y-6">
          <div className="h-8 w-48 rounded bg-slate-100" />
          <div className="grid gap-8 md:grid-cols-[1fr_360px]">
            <div className="h-96 rounded-2xl bg-slate-100" />
            <div className="h-80 rounded-2xl bg-slate-100" />
          </div>
        </div>
      </main>
    );
  }

  // Error
  if (cartError || addressesError) {
    return (
      <main className="mx-auto max-w-6xl px-4 py-16">
        <div className="rounded-2xl border border-red-100 bg-white p-8 text-center">
          <h1 className="text-2xl font-bold text-slate-900">
            Unable to load checkout
          </h1>

          <p className="mt-3 text-sm text-slate-500">
            We couldn't load your cart or address information. Please try again.
          </p>

          <Link
            to="/cart"
            className="mt-6 inline-flex items-center gap-2 rounded-xl bg-primary px-5 py-3 text-sm font-semibold text-white"
          >
            <ArrowLeft size={17} />
            Back to Cart
          </Link>
        </div>
      </main>
    );
  }

  // Empty cart
  if (cart.length === 0) {
    return (
      <main className="flex min-h-[65vh] items-center justify-center px-4">
        <div className="max-w-md text-center">
          <div className="mx-auto flex h-20 w-20 items-center justify-center rounded-full bg-slate-100">
            <ShoppingBag size={32} className="text-slate-400" />
          </div>

          <h1 className="mt-6 text-2xl font-bold text-slate-900">
            Your cart is empty
          </h1>

          <p className="mt-2 text-sm text-slate-500">
            Looks like you haven't added anything to your cart yet.
          </p>

          <Link
            to="/store"
            className="mt-6 inline-flex items-center gap-2 rounded-xl bg-primary px-6 py-3 text-sm font-semibold text-white transition hover:opacity-90"
          >
            Continue Shopping
          </Link>
        </div>
      </main>
    );
  }

  return (
    <main className="min-h-screen bg-slate-50/60 px-4 py-3 sm:px-6 lg:px-8">
      <div className="mx-auto max-w-6xl">
        {/* Header */}
        <div className="mb-3">
          <Back />

          <h1 className="text-3xl font-bold tracking-tight text-slate-900">
            Checkout
          </h1>

          <p className="mt-1 text-sm text-slate-500">
            Confirm your delivery address and review your order.
          </p>
        </div>

        <div className="grid items-start gap-8 lg:grid-cols-[1fr_380px]">
          {/* Left Column */}
          <div className="space-y-6">
            {/* Shipping Address */}
            <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm sm:p-7">
              <div className="flex items-center justify-between gap-3">
                <div className="flex items-center gap-3">
                  <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-slate-100 text-slate-700">
                    <MapPin size={19} />
                  </div>

                  <div>
                    <h2 className="text-lg font-bold text-slate-900">
                      Shipping Address
                    </h2>

                    <p className="text-xs text-slate-500">
                      Where should we deliver your order?
                    </p>
                  </div>
                </div>

                <button
                  type="button"
                  onClick={() => setIsAddressModalOpen(true)}
                  className="inline-flex shrink-0 items-center gap-2 rounded-lg bg-primary px-3 py-2 text-sm font-semibold text-white transition hover:opacity-90"
                >
                  <Plus size={16} />
                  Add New Address
                </button>
              </div>

              {addresses.length === 0 ? (
                <div className="mt-6 rounded-xl border border-dashed border-slate-300 p-6 text-center">
                  <MapPin size={28} className="mx-auto text-slate-400" />

                  <p className="mt-3 font-semibold text-slate-800">
                    No saved addresses
                  </p>

                  <p className="mt-1 text-sm text-slate-500">
                    Add a delivery address before placing your order.
                  </p>
                </div>
              ) : (
                <div className="mt-6 grid gap-4 sm:grid-cols-2">
                  {addresses.map((address) => (
                    <AddressCard
                      key={address.id}
                      address={address}
                      selected={selectedAddressId === address.id}
                      onSelect={setSelectedAddressId}
                    />
                  ))}
                </div>
              )}
            </section>

            {/* Order Items */}
            <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm sm:p-7">
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-3">
                  <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-slate-100 text-slate-700">
                    <Package size={19} />
                  </div>

                  <div>
                    <h2 className="text-lg font-bold text-slate-900">
                      Order Items
                    </h2>

                    <p className="text-xs text-slate-500">
                      {cart.length} products in your cart
                    </p>
                  </div>
                </div>

                <Link
                  to="/cart"
                  className="text-xs font-semibold text-primary hover:underline"
                >
                  Edit Cart
                </Link>
              </div>

              <div className="mt-6 divide-y divide-slate-100">
                {cart.map(({ product, quantity }) => (
                  <div
                    key={product.id}
                    className="flex gap-4 py-4 first:pt-0 last:pb-0"
                  >
                    <div className="flex h-20 w-20 shrink-0 items-center justify-center rounded-xl bg-slate-50 p-2">
                      <img
                        src={product.thumbnail}
                        alt={product.title}
                        className="h-full w-full object-contain"
                      />
                    </div>

                    <div className="min-w-0 flex-1">
                      <p className="line-clamp-2 text-sm font-semibold text-slate-800">
                        {product.title}
                      </p>

                      <p className="mt-2 text-xs text-slate-500">
                        Quantity: {quantity}
                      </p>

                      <p className="mt-2 text-sm font-bold text-slate-900">
                        {formatCurrency(
                          product.price === null
                            ? null
                            : product.price * quantity,
                        )}
                      </p>
                    </div>
                  </div>
                ))}
              </div>
            </section>
          </div>

          {/* Right Column - Summary */}
          <aside className="h-fit rounded-2xl border border-slate-200 bg-white p-5 shadow-sm sm:p-6 lg:sticky lg:top-6">
            <h2 className="text-xl font-bold text-slate-900">
              Order Summary
            </h2>

            <div className="mt-6 space-y-4">
              <div className="flex justify-between text-sm">
                <span className="text-slate-500">Subtotal</span>

                <span className="font-semibold text-slate-900">
                  {formatCurrency(subtotal)}
                </span>
              </div>

              <div className="flex justify-between text-sm">
                <span className="flex items-center gap-2 text-slate-500">
                  <Truck size={16} />
                  Shipping
                </span>

                <span className="font-semibold text-green-600">
                  {shipping === 0 ? "Free" : formatCurrency(shipping)}
                </span>
              </div>

              {hasUnavailablePrice && (
                <div className="rounded-xl bg-amber-50 p-3 text-xs leading-5 text-amber-800">
                  Some products have unavailable prices. Update your cart before
                  placing the order.
                </div>
              )}

              <div className="border-t border-slate-200 pt-5">
                <div className="flex items-center justify-between">
                  <span className="font-semibold text-slate-900">
                    Estimated Total
                  </span>

                  <span className="text-xl font-bold text-slate-900">
                    {formatCurrency(total)}
                  </span>
                </div>

                <p className="mt-3 text-xs leading-5 text-slate-400">
                  The final amount is calculated and verified by the server
                  using current product prices.
                </p>
              </div>

              <button
                type="button"
                onClick={handlePlaceOrder}
                disabled={
                  addresses.length === 0 ||
                  !selectedAddressId ||
                  hasUnavailablePrice ||
                  createOrder.isPending
                }
                className="flex w-full items-center justify-center gap-2 rounded-xl bg-primary px-5 py-3.5 text-sm font-semibold text-white transition hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-50"
              >
                <ShoppingBag size={18} />

                {createOrder.isPending
                  ? "Placing Order..."
                  : "Place Order"}
              </button>

              <Link
                to="/cart"
                className="block text-center text-sm font-medium text-slate-500 transition hover:text-slate-900"
              >
                Return to Cart
              </Link>
            </div>

            {/* Security Information */}
            <div className="mt-6 flex items-start gap-3 border-t border-slate-100 pt-5">
              <ShieldCheck size={19} className="shrink-0 text-green-600" />

              <p className="text-xs leading-5 text-slate-500">
                Your order is validated by Kinetic's backend before it is
                created.
              </p>
            </div>
          </aside>
        </div>
      </div>
      <AddressModal
        open={isAddressModalOpen}
        isSaving={addAddress.isPending}
        onSubmit={handleAddAddress}
        onCancel={() => setIsAddressModalOpen(false)}
      />
    </main>
  );
};

export default Checkout;