import { Button, Card, Tag } from "antd";
import { MapPin, Pencil, Trash2 } from "lucide-react";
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
      className={onSelect ? "cursor-pointer" : ""}
      onClick={() => onSelect?.(address.id)}
      style={
        selected
          ? { borderColor: "#1677ff", backgroundColor: "#f0f7ff" }
          : undefined
      }
    >
      {/* Address heading */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <MapPin size={18} />
          <span className="font-medium">{address.label}</span>
          {address.isDefault && <Tag color="blue">Default</Tag>}
        </div>

        <div className="flex gap-2">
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
      <div className="mt-3 space-y-1 text-sm">
        <p className="font-medium">{address.fullName}</p>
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
