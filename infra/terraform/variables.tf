variable "project_name" { type = string }
variable "location" { type = string  default = "eastus" }
variable "resource_group_name" { type = string default = null }
variable "acr_sku" { type = string default = "Basic" }