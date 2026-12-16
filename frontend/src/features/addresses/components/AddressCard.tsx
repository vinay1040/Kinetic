import { Button, Card, Tag } from "antd";
import { Check, MapPin, Pencil, Trash2 } from "lucide-react";
import type { Address } from "../types/address.types";

interface AddressCardProps {
  address: Address;
  selected?: boolean;
  onSelect?: (addressId: string) => void;
  onEdit?: (address: Address) => void;
  onDelete?: (addressId: string) => void;
}

export const AddressCard = ({
  address,
  selected = false,
  onSelect,
  onEdit,
  onDelete,
}: AddressCardProps) => {
  return (
    <Card
      className={`h-full transition-all duration-200 ${
        onSelect
          ? "cursor-pointer hover:!border-blue-300 hover:shadow-sm"
          : ""
      } ${
        selected
          ? "!border-blue-500 !bg-blue-50 shadow-sm"
          : "border-slate-200"
      }`}
      onClick={() => onSelect?.(address.id)}
    >
      <div className="flex items-start justify-between gap-3">
        <div className="flex min-w-0 items-center gap-2">
          <MapPin size={18} className="shrink-0 text-slate-500" />

          <span className="font-medium text-slate-800">
            {address.label}
          </span>

          {address.isDefault && (
            <Tag color="blue">Default</Tag>
          )}
        </div>

        <div className="flex shrink-0 items-center gap-2">
          {onSelect && (
            <div
              className={`flex h-5 w-5 items-center justify-center rounded-full border-2 ${
                selected
                  ? "border-blue-600 bg-blue-600 text-white"
                  : "border-slate-300 bg-white"
              }`}
            >
              {selected && <Check size={12} strokeWidth={3} />}
            </div>
          )}

          {onEdit && (
            <Button
              icon={<Pencil size={16} />}
              onClick={(event) => {
                event.stopPropagation();
                onEdit(address);
              }}
              className="!border-none"
            />
          )}

          {onDelete && (
            <Button
              danger
              icon={<Trash2 size={16} />}
              onClick={(event) => {
                event.stopPropagation();
                onDelete(address.id);
              }}
              className="!border-none"
            />
          )}
        </div>
      </div>

      <div className="mt-4 space-y-1.5 text-sm text-slate-600">
        <p className="font-semibold text-slate-800">
          {address.fullName}
        </p>

        <p>{address.phone}</p>

        <p>
          {address.addressLine1}
          {address.addressLine2 && `, ${address.addressLine2}`}
        </p>

        <p>
          {address.city}, {address.state} - {address.postalCode}
        </p>

        <p>{address.country}</p>
      </div>
    </Card>
  );
};