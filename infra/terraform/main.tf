locals { rg_name = coalesce(var.resource_group_name, "${var.project_name}-rg") }
resource "azurerm_resource_group" "rg" { name = local.rg_name location = var.location }
output "resource_group" { value = azurerm_resource_group.rg.name }