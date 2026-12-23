import { Button as ButtonPrimitive } from "@base-ui/react/button";
import { cva, type VariantProps } from "class-variance-authority";
import { cn } from "@/lib/utils";
import type { ComponentProps } from "react";

const variants = cva("button", {
  variants: {
    variant: {
      default: "button-primary",
      outline: "button-outline",
      ghost: "button-ghost",
    },
  },
  defaultVariants: { variant: "default" },
});
type Props = Omit<ComponentProps<typeof ButtonPrimitive>, "className"> &
  VariantProps<typeof variants> & { className?: string };
export function Button({ className, variant, ...props }: Props) {
  return (
    <ButtonPrimitive
      className={cn(variants({ variant }), className)}
      {...props}
    />
  );
}
