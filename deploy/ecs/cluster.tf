# Placeholder Terraform for ECS cluster
# Configure AWS credentials and region before use
provider "aws" {
  region = "us-east-1"
}

resource "aws_ecs_cluster" "mlms_cluster" {
  name = "mlms-cluster"
}
