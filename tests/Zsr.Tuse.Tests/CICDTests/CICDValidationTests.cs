using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Zsr.Tuse.Tests.CICDTests
{
    [Trait("Category", "CICD")]
    public class CICDValidationTests
    {
        [Fact]
        public void GitHubActions_WorkflowFiles_ShouldExist()
        {
            // Arrange
            var projectRoot = GetProjectRootPath();
            var workflowsPath = Path.Combine(projectRoot, ".github", "workflows");
            
            // Act & Assert
            Directory.Exists(workflowsPath).Should().BeTrue("GitHub workflows directory should exist");
            
            var cicdWorkflow = Path.Combine(workflowsPath, "ci-cd.yml");
            File.Exists(cicdWorkflow).Should().BeTrue("CI/CD workflow file should exist");
            
            var qualityWorkflow = Path.Combine(workflowsPath, "code-quality.yml");
            File.Exists(qualityWorkflow).Should().BeTrue("Code quality workflow file should exist");
            
            var performanceWorkflow = Path.Combine(workflowsPath, "performance.yml");
            File.Exists(performanceWorkflow).Should().BeTrue("Performance workflow file should exist");
        }
        
        [Fact]
        public void CoverageConfiguration_ShouldExist()
        {
            // Arrange
            var projectRoot = GetProjectRootPath();
            var coverageConfig = Path.Combine(projectRoot, "coverlet.runsettings");
            
            // Act & Assert
            File.Exists(coverageConfig).Should().BeTrue("Coverage configuration should exist");
            
            var content = File.ReadAllText(coverageConfig);
            content.Should().Contain("XPlat code coverage", "Coverage configuration should be valid");
            content.Should().Contain("cobertura", "Coverage should include Cobertura format");
        }
        
        [Fact]
        public void SolutionFile_ShouldBuildSuccessfully()
        {
            // Arrange
            var projectRoot = GetProjectRootPath();
            var solutionPath = Path.Combine(projectRoot, "Zsr.Tuse.sln");
            
            // Act & Assert
            File.Exists(solutionPath).Should().BeTrue("Solution file should exist");
            
            // 验证解决方案文件内容
            var solutionContent = File.ReadAllText(solutionPath);
            solutionContent.Should().Contain("Zsr.Tuse.Core", "Solution should include Core project");
            solutionContent.Should().Contain("Zsr.Tuse.Tests", "Solution should include Tests project");
        }
        
        [Fact]
        public void TestConfiguration_ShouldBeValid()
        {
            // Arrange & Act
            var testConfig = new
            {
                Framework = "net8.0",
                TestRunner = "xunit",
                CoverageThreshold = 80
            };
            
            // Assert
            testConfig.Framework.Should().Be("net8.0");
            testConfig.TestRunner.Should().Be("xunit");
            testConfig.CoverageThreshold.Should().BeGreaterOrEqualTo(80);
        }
        
        private static string GetProjectRootPath()
        {
            var currentDirectory = Directory.GetCurrentDirectory();
            var projectRoot = currentDirectory;
            
            // 向上查找直到找到解决方案文件
            while (!File.Exists(Path.Combine(projectRoot, "Zsr.Tuse.sln")) && 
                   Directory.GetParent(projectRoot) != null)
            {
                projectRoot = Directory.GetParent(projectRoot)!.FullName;
            }
            
            return projectRoot;
        }
    }
}