import { ProductSupport } from "~/components/product-support/product-support";
import type { Route } from "./+types/home";

export function meta({}: Route.MetaArgs) {
  return [
    { title: "InnoShop" },
    { name: "description", content: "Welcome to React Router!" },
  ];
}

export default function Home() {
  return <ProductSupport />;
}
