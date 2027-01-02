import { FilmsPage } from "@/pages/FilmsPage";
import { createFileRoute } from '@tanstack/react-router'

export const Route = createFileRoute('/')({
  component: FilmsPage,
})